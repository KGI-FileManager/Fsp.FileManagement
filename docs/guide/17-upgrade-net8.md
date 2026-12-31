# 改用 .NET 8 的內容

[← 回到主目錄](README.md)

> **.NET 8 已於 2026-11-10 結束支援**，不再提供安全更新。來源：[Microsoft .NET 部落格](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/)。.NET 10 的支援到 2028 年 11 月。既有程式仍可以執行，但上線前建議先和提出需求的單位確認。

這份文件說明新版和 2026-12-29 的 .NET 10 版有什麼不同，以及已經開始開發的專案如何更新。

**已有組員寫好的程式時，不要用新版整個覆蓋。** 請開一條 `common/net8` 分支，依下面的清單逐一更新，合併後再通知組員同步。

## 一、改用 .NET 8 必須修改

只需要換版本時，做完這一節即可。

| 檔案 | 修改 | 原因 |
| :--- | :--- | :--- |
| `Directory.Build.props` | `net10.0` → `net8.0` | 指定編譯版本 |
| `global.json` | `10.0.100` → `8.0.100` | 指定 SDK 版本，每個人都要安裝 .NET 8 SDK |
| `Api/Fsp.FileManagement.Api.csproj` | 移除 `Microsoft.AspNetCore.OpenApi` 與 `Swashbuckle.AspNetCore.SwaggerUI`，改用 `Swashbuckle.AspNetCore` 9.0.x，並產生 XML 註解檔 | 內建的 OpenAPI 產生功能從 .NET 9 才有 |
| `Api/Program.cs` | 見下方 | 同上 |
| `Api/Dockerfile` | `sdk:10.0`、`aspnet:10.0` → `8.0` | 部署使用相同版本 |
| `Fsp.FileManagement.slnx` | 刪除，改用 `Fsp.FileManagement.sln` | .NET 8 SDK 的指令不支援 `.slnx`；兩個檔案同時存在時，`dotnet build` 也無法判斷要用哪一個 |
| `config/appsettings.filemanagement.json` | 日誌加上 `ExceptionHandlerMiddleware: None` | .NET 8 會把已處理的業務錯誤也記成系統錯誤，關閉後由自己的 `ApiExceptionHandler` 記錄 |
| `.gitattributes` | 加上 `*.sln text eol=crlf` | 避免 Visual Studio 開啟方案後出現換行異動 |

`Program.cs` 的修改：

```diff
-builder.Services.AddOpenApi();
+builder.Services.AddSwaggerGen(options =>
+{
+    options.SwaggerDoc("v1", new OpenApiInfo { Title = "檔案管理 API", Version = "v1" });
+    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "Fsp.FileManagement.Api.xml"));
+});
```

```diff
-    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "檔案管理 API"));
+    app.UseSwagger();
+    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "檔案管理 API"));
```

```diff
-    app.MapOpenApi().AllowAnonymous();
```

其他後端程式不需要因為版本修改。組員自己新增的程式，請對照[規範與協作](16-rules.md)的「.NET 8 沒有的功能」檢查。

修改後刪除所有 `bin` 與 `obj` 資料夾，再重新建置，避免沿用舊版本的暫存檔。

## 二、功能調整

這些是 2026-12-30 討論後定案的內容，和 .NET 版本無關。

| 項目 | 舊版 | 新版 | 主要檔案 |
| :--- | :--- | :--- | :--- |
| 前端結構 | 四個 module、四個頁面 | 一個文件管理中心，以元件分工 | 整個 `Client` 資料夾 |
| 刪除 | 刪除整份文件 | 刪除指定版本 | `DeleteVersionRequest`、`EditController`、`DocumentAction.DeleteVersion`、`FunctionIds.DeleteVersion` |
| 版本管理權限 | 經辦可用，主管不能上傳新版本 | 只有主管可用 | `appsettings.filemanagement.Development.json` 的 `DevGroups` |
| 上傳限制 | 10 個、單檔 20 MB | 5 個、單檔與合計都是 10 MB，不含 pptx、png | `FileRules`、`UploadDocumentsRequestValidator`、`UploadService`、`nginx.conf` |
| 功能清單 | 上傳、版本、刪除、分享各有選單編號 | 只保留選單 3010，按鈕使用 API 編號 | `functions_Seed.sql`、`functions_TestSeed.sql` |

後端類別已改名，組員若使用過舊名稱，要一起修改：

| 舊名稱 | 新名稱 |
| :--- | :--- |
| `DeleteDocumentRequest` | `DeleteVersionRequest`，多一個 `VersionNumber` |
| `DocumentAction.Delete` | `DocumentAction.DeleteVersion` |
| `FunctionIds.DeleteDocument` | `FunctionIds.DeleteVersion`，編號仍是 3204 |

如果已經在資料庫執行過舊版 `functions_Seed.sql`，重新執行不會更新既有資料。請先用舊版檔案最後的 Rollback Script 移除，再執行新版。`group_functions` 若引用了 3020、3030、3040、3050、3060，也要一併清除。

## 三、註解

所有程式檔都補上檔案開頭說明與逐行註解。這一項沒有改變程式的行為，但**每個檔案都會顯示為已修改**。

合併組員的程式時，建議先完成第一節與第二節，確認可以執行後，再單獨用一次提交加入註解，比較容易看出真正的程式變更。

## 四、更新後的確認

```powershell
dotnet --version                  # 應為 8.0 開頭
dotnet build src/Fsp.FileManagement.Api
dotnet test tests/Fsp.FileManagement.Tests

cd src/Fsp.FileManagement.Client
npm install
npm run type-check
npm run test
```

再開啟 `http://localhost:5090/swagger`，看得到 API 清單就代表 Swagger 已更新完成。

若專案中有 `Areas/Permission/Controllers/HomeController.cs`，請確認用途。本專案不使用 MVC 畫面，且它沒有標示 `[Area]`，架構測試會失敗。
