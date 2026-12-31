// ============================================================================
// 檔案：Program.cs
// 用途：後端程式的起點。負責讀取設定、註冊所有服務，並決定每個請求要經過哪些步驟
// 說明：分成兩段：前半段用 builder 註冊服務，後半段用 app 排列處理步驟。步驟的順序有意義，例如要先確認使用者是誰，才能檢查權限
// 使用：啟動後端時由 .NET 自動執行
// 注意：屬於共用檔案，修改前先通知全組；更換權限系統時，只需要換掉 AddPermissionArea 那一行
// ============================================================================

using Fsp.FileManagement.Api.Areas.Edit.Extensions; // 版本（人員二）的註冊方法
using Fsp.FileManagement.Api.Areas.Permission.Extensions; // 權限（人員四）的註冊方法
using Fsp.FileManagement.Api.Areas.Share.Extensions; // 查詢與分享（人員三）的註冊方法
using Fsp.FileManagement.Api.Areas.Upload.Extensions; // 上傳（人員一）的註冊方法
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Extensions; // 後端共用的註冊方法
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Http.Features; // 表單大小限制的設定
using Microsoft.OpenApi.Models; // API 文件的格式

WebApplicationBuilder builder = WebApplication.CreateBuilder(args); // 建立網站的設定工具；args 是啟動時輸入的參數

// 組態載入順序：基礎 → 環境 → 環境變數（優先度最高）。
string environmentName = builder.Environment.EnvironmentName;
builder.Configuration // 開始指定設定檔的來源；後載入的會覆蓋先載入的
    .SetBasePath(builder.Environment.ContentRootPath) // 設定檔的路徑從專案根目錄開始算
    // 基礎設定，一定要存在；修改後要重新啟動才會生效
    .AddJsonFile("config/appsettings.filemanagement.json", optional: false, reloadOnChange: false)
    // 目前環境的設定，例如 Development；沒有這個檔案也能啟動
    .AddJsonFile($"config/appsettings.filemanagement.{environmentName}.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables(); // 環境變數，優先度最高；密碼等機密由這裡提供

builder.Services.AddWebDefaults(); // 註冊 Controller、統一回應格式與錯誤處理
builder.Services.AddSwaggerGen(options => // 註冊 Swagger，自動產生 API 說明；.NET 8 使用 Swashbuckle 套件
{
    // API 文件的名稱與版本；v1 會成為網址的一部分
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "檔案管理 API", Version = "v1" });
    // 讀取程式中的 XML 註解，顯示成 Swagger 上的中文說明
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "Fsp.FileManagement.Api.xml"));
});

// 共用元件與安全機制。
builder.Services.AddCommon(builder.Configuration);
builder.Services.AddAppSecurity(builder.Configuration, builder.Environment); // 註冊登入、功能權限與文件權限的檢查

// 權限資料來源；改接整合後的權限系統時，只換這一行。
builder.Services.AddPermissionArea(builder.Configuration, builder.Environment);

builder.Services.AddUploadArea(); // 註冊人員一的 Service 與檢核器
builder.Services.AddEditArea(); // 註冊人員二的 Service
builder.Services.AddShareArea(); // 註冊人員三的 Service

// 請求總量上限採單批總容量，另留 1 MB 給表單欄位；IIS 的預設上限約 28 MB，之後調大超過時才需要一起調整。
FileRuleOptions fileRules =
    // 讀取 FileRules 設定；沒有設定時使用空的預設值
    builder.Configuration.GetSection(FileRuleOptions.SectionName).Get<FileRuleOptions>() ?? new FileRuleOptions();
long maxRequestBytes = fileRules.MaxTotalSizeBytes + (1024 * 1024); // 單次請求的上限：總容量 10 MB 加上表單 1 MB
// 設定 .NET 內建伺服器可接收的請求大小
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxRequestBytes);
// 設定含檔案表單的大小上限，須與上一行一致
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = maxRequestBytes);

WebApplication app = builder.Build(); // 依照上面的註冊內容建立網站；之後不能再註冊服務

app.UseRequestContext(); // 第一步：產生追蹤碼，之後的步驟都能使用
app.UseExceptionHandler(); // 第二步：攔截後續步驟的例外，交給 ApiExceptionHandler 轉成統一格式
app.UseUnifiedStatusCodes(); // 第三步：替 401、403、404 等空白回應補上統一格式

if (app.Environment.IsDevelopment()) // 只在開發環境啟用，正式環境不會開放
{
    app.UseSwagger(); // 提供 API 文件的 JSON，網址為 /swagger/v1/swagger.json
    // 提供 Swagger 測試網頁，網址為 /swagger
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "檔案管理 API"));
}

app.UseRouting(); // 第四步：依網址找出要執行的 API
app.UseAuthentication(); // 第五步：確認使用者是誰，須放在授權之前
app.UseAuthorization(); // 第六步：確認使用者能不能呼叫這支 API

app.MapControllers(); // 將所有 Controller 的網址加入網站
app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous().ExcludeFromDescription(); // 開啟後端首頁時，轉到 Swagger

if (app.Environment.IsDevelopment()) // 只在開發環境啟用，正式環境不會開放
{
    // 切換測試帳號，例如 /api/dev/login/manager01；由前端網址開啟時會回到前端首頁。
    app.MapGet("/api/dev/login/{userId}", (string userId, HttpContext httpContext) =>
    {
        httpContext.Response.Cookies.Append( // 把測試帳號記在瀏覽器的 Cookie
            // HttpOnly 讓網頁程式讀不到；Lax 避免其他網站冒用
            DevAuthHandler.CookieName, userId, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
        return Results.Redirect("/"); // 切換後回到首頁
    }).AllowAnonymous().ExcludeFromDescription(); // 不需登入即可使用，且不列入 Swagger
}

app.Run(); // 啟動網站並持續等待請求
