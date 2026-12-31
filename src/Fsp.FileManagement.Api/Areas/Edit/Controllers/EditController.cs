// ============================================================================
// 檔案：EditController.cs
// 用途：人員二的 API 入口，共四支：上傳新版本、版本清單、下載歷史版本、刪除指定版本
// 說明：路由、權限編號與輸入格式都已完成，方法內容目前回傳 501
// 使用：前端 editApi.ts 與 Swagger
// 注意：只有主管群組具有這四個功能。刪除只針對指定版本，不可刪除整份文件
// ============================================================================

using Fsp.FileManagement.Api.Areas.Edit.Models; // 版本（人員二）的資料格式
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Areas.Edit.Controllers; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 版本管理 API：上傳新版本、查詢、下載與刪除指定版本。
/// </summary>
[Area("Edit")]
[ApiController] // 啟用 API 專用行為，例如自動檢查輸入格式
[Route("api/edit/documents/versions")] // 這個 Controller 的共同網址：/api/edit/documents/versions
[Authorize] // 必須登入才能使用這個 Controller
public sealed class EditController : ControllerBase // ControllerBase 提供 API 常用的功能
{
    private const string Owner = "人員二"; // 負責人員，用於「尚未實作」的訊息

    /// <summary>sd-api-201 上傳新版本，保留所有舊版本。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("upload")]
    [RequireFunction(FunctionIds.UploadVersion)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> UploadVersionAsync( // API 方法；回傳統一格式
        [FromForm] UploadVersionRequest request, CancellationToken cancellationToken) // 內容來自含檔案的表單
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-202 查詢版本清單。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("query")]
    [RequireFunction(FunctionIds.GetVersions)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> GetVersionsAsync( // API 方法；回傳統一格式
        [FromQuery] string documentId, CancellationToken cancellationToken) // 文件識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-203 下載指定的歷史版本。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="versionNumber">版本號。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("download/history")]
    [RequireFunction(FunctionIds.DownloadHistoryVersion)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<IActionResult> DownloadHistoryAsync( // API 方法；回傳統一格式或檔案
        // 文件識別碼與版本號來自網址的查詢條件
        [FromQuery] string documentId, [FromQuery] int versionNumber, CancellationToken cancellationToken)
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-204 主管軟刪除指定版本，不刪實體檔；刪除最後一個版本時，文件一併標記刪除。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("delete")]
    [RequireFunction(FunctionIds.DeleteVersion)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> DeleteVersionAsync( // API 方法；回傳統一格式
        [FromBody] DeleteVersionRequest request, CancellationToken cancellationToken) // 內容來自請求本文的 JSON
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }
}
