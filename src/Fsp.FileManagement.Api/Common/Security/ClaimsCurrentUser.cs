// ============================================================================
// 檔案：ClaimsCurrentUser.cs
// 用途：從登入身分取得員工代號、部門、群組與功能
// 說明：實作 ICurrentUser，讓 Service 不必認識 HttpContext
// 使用：所有需要知道目前使用者的 Service
// 注意：缺少必要資料時會擲回錯誤，不會以空白繼續執行
// ============================================================================

using System.Security.Claims; // 登入身分資料（Claims）
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Http; // HTTP 請求與回應

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 由登入 Claims 取得目前使用者。
/// </summary>
public sealed class ClaimsCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor; // 用來取得目前請求的工具

    /// <summary>初始化 <see cref="ClaimsCurrentUser"/> 的新執行個體。</summary>
    /// <param name="accessor">HttpContext 存取器。</param>
    public ClaimsCurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor ?? throw new ArgumentNullException(nameof(accessor)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <inheritdoc />
    public string UserId => GetRequired(ClaimTypes.NameIdentifier);

    /// <inheritdoc />
    public string DepartmentId => GetRequired(AppClaimTypes.Department);

    /// <inheritdoc />
    public IReadOnlyCollection<string> GroupNumbers =>
        GetPrincipal().FindAll(AppClaimTypes.Group).Select(claim => claim.Value).ToArray(); // 找出所有群組 Claim，並取出群組編號

    /// <inheritdoc />
    public bool HasFunction(long functionId)
    {
        // Claims 裡有這個功能編號就代表可以使用
        return GetPrincipal().HasClaim(AppClaimTypes.Function, AppClaimTypes.ToFunctionValue(functionId));
    }

    private ClaimsPrincipal GetPrincipal() // 取得已登入的身分；沒有登入時擲回 401
    {
        ClaimsPrincipal? principal = _accessor.HttpContext?.User; // 從目前的請求取得身分
        if (principal?.Identity?.IsAuthenticated != true) // 沒有身分，或尚未通過登入
        {
            throw new AppException(401, ErrorCodes.Unauthenticated, "請先登入"); // 回傳 401，請使用者登入
        }

        return principal; // 已登入，回傳身分
    }

    private string GetRequired(string claimType) // 取得一定要有的 Claim；缺少時擲回 403
    {
        // 找到時回傳內容，找不到時擲回 403
        return GetPrincipal().FindFirst(claimType)?.Value ?? throw AppException.Forbidden("登入身分資料不完整");
    }
}
