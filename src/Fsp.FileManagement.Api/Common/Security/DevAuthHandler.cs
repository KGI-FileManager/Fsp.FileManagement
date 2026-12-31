// ============================================================================
// 檔案：DevAuthHandler.cs
// 用途：開發環境的測試登入：依 Cookie 決定目前是哪個帳號
// 說明：每個請求都會執行，重新讀取權限後產生登入身分，因此修改測試權限後重新整理就會生效
// 使用：SecurityServiceExtensions 註冊
// 注意：不檢查密碼，絕對不可用於正式環境
// ============================================================================

using System.Security.Claims; // 登入身分資料（Claims）
using System.Text.Encodings.Web; // 網址編碼
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Authentication; // 登入驗證功能
using Microsoft.Extensions.Logging; // 日誌功能
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 僅供開發環境使用：以 Cookie 切換測試帳號，不驗證密碼。
/// </summary>
public sealed class DevAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    /// <summary>驗證配置名稱。</summary>
    public const string SchemeName = "DevAuth";

    /// <summary>切換帳號用的 Cookie 名稱。</summary>
    public const string CookieName = "dev-user";

    private readonly IUserPermissionProvider _permissionProvider; // 使用者權限的來源
    private readonly DevAuthOptions _devOptions; // 測試登入的設定

    /// <summary>初始化 <see cref="DevAuthHandler"/> 的新執行個體。</summary>
    /// <param name="options">驗證配置選項。</param>
    /// <param name="loggerFactory">日誌工廠。</param>
    /// <param name="encoder">URL 編碼器。</param>
    /// <param name="permissionProvider">使用者權限來源。</param>
    /// <param name="devOptions">測試登入組態。</param>
    public DevAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options, // 驗證機制本身的設定，由 .NET 提供
        ILoggerFactory loggerFactory, // 日誌工具，由 .NET 提供
        UrlEncoder encoder, // 網址編碼工具，由 .NET 提供
        IUserPermissionProvider permissionProvider, // 使用者權限的來源
        IOptions<DevAuthOptions> devOptions) // 測試登入的設定
        : base(options, loggerFactory, encoder) // 把 .NET 需要的物件交給父類別
    {
        ArgumentNullException.ThrowIfNull(devOptions); // 沒有提供設定時立即報錯
        // 保存注入的物件；沒有提供時立即報錯
        _permissionProvider = permissionProvider ?? throw new ArgumentNullException(nameof(permissionProvider));
        _devOptions = devOptions.Value; // 取出設定值並保存
    }

    /// <inheritdoc />
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string userId = Request.Cookies[CookieName] ?? _devOptions.DefaultUserId; // 從 Cookie 取得帳號；沒有時使用預設帳號
        UserPermission user; // 存放查到的使用者權限
        try // 嘗試執行，失敗時跳到 catch
        {
            // 依帳號取得身分與權限；使用者離開時停止查詢
            user = await _permissionProvider.GetAsync(userId, Context.RequestAborted);
        }
        catch (AppException exception) // 帳號不存在或已離職
        {
            return AuthenticateResult.Fail(exception.Message); // 登入失敗，並記錄原因
        }

        var claims = new List<Claim> // Claim 是登入後隨身攜帶的身分資料
        {
            new(ClaimTypes.NameIdentifier, user.UserId), // 員工代號
            new(ClaimTypes.Name, user.UserName), // 員工姓名
            new(AppClaimTypes.Department, user.DepartmentId) // 部門代號
        };
        // 每個群組產生一筆 Claim，用於判斷分享
        claims.AddRange(user.Groups.Select(group => new Claim(AppClaimTypes.Group, group.GroupNumber)));
        claims.AddRange(user.FunctionIds.Select( // 每個功能產生一筆 Claim，用於判斷功能權限
            // 功能編號轉成文字後存入
            functionId => new Claim(AppClaimTypes.Function, AppClaimTypes.ToFunctionValue(functionId))));

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName)); // 把所有 Claim 組成登入身分
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName)); // 登入成功
    }
}
