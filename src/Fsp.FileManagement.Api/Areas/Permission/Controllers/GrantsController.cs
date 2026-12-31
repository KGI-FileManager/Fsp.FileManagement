// ============================================================================
// 檔案：GrantsController.cs
// 用途：測試用的群組授權 API：查詢、新增、更新群組的可用功能
// 說明：正式環境由跨組共用的權限功能維護，因此加上 DevelopmentOnly
// 使用：Swagger
// 注意：只可連接自己的測試資料庫，不可修改跨組共用的 FSP_CORE
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Filters; // 權限（人員四）的篩選器
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Areas.Permission.Controllers; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 測試用的群組功能授權 API。正式環境由跨組共用的權限功能維護，因此只在開發環境開放。
/// </summary>
[Area("Permission")]
[ApiController] // 啟用 API 專用行為，例如自動檢查輸入格式
[Route("api/me/grants")] // 這個 Controller 的共同網址：/api/me/grants
[Authorize] // 必須登入才能使用這個 Controller
[DevelopmentOnly] // 只在開發環境開放，其他環境回傳 404
public sealed class GrantsController : ControllerBase // ControllerBase 提供 API 常用的功能
{
    private const string Owner = "人員四，測試用"; // 負責人員，用於「尚未實作」的訊息

    /// <summary>sd-api-402 查詢群組與可用功能。</summary>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("query")]
    [RequireFunction(FunctionIds.GetGrants)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> GetGrantsAsync(CancellationToken cancellationToken) // API 方法；回傳統一格式
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-403 為群組新增可用功能。</summary>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("insert")]
    [RequireFunction(FunctionIds.CreateGrant)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> CreateGrantAsync(CancellationToken cancellationToken) // API 方法；回傳統一格式
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-404 更新群組的可用功能。</summary>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("update")]
    [RequireFunction(FunctionIds.UpdateGrant)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> UpdateGrantAsync(CancellationToken cancellationToken) // API 方法；回傳統一格式
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }
}
