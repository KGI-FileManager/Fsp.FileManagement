// ============================================================================
// 檔案：ShareController.cs
// 用途：人員三的 API 入口，共六支：查詢、預覽、下載、建立分享、分享紀錄、撤銷分享
// 說明：路由、權限編號與輸入格式都已完成，方法內容目前回傳 501
// 使用：前端 shareApi.ts 與 Swagger
// 注意：預覽與下載回傳檔案，因此使用 IActionResult，不包成統一格式
// ============================================================================

using Fsp.FileManagement.Api.Areas.Share.Models; // 查詢與分享（人員三）的資料格式
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Areas.Share.Controllers; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 文件查詢、預覽、下載與分享 API。
/// </summary>
[Area("Share")]
[ApiController] // 啟用 API 專用行為，例如自動檢查輸入格式
[Route("api/share")] // 這個 Controller 的共同網址：/api/share
[Authorize] // 必須登入才能使用這個 Controller
public sealed class ShareController : ControllerBase // ControllerBase 提供 API 常用的功能
{
    private const string Owner = "人員三"; // 負責人員，用於「尚未實作」的訊息

    /// <summary>sd-api-301 依條件查詢文件清單，只回傳 GetScope 範圍內的文件，含有效分享。</summary>
    /// <param name="request">查詢條件。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("documents")]
    [RequireFunction(FunctionIds.SearchDocuments)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> SearchAsync( // API 方法；回傳統一格式
        // 查詢條件來自網址；取消標記在使用者離開時停止執行
        [FromQuery] SearchDocumentsRequest request, CancellationToken cancellationToken)
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-302 預覽目前版本。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("documents/preview")]
    [RequireFunction(FunctionIds.PreviewDocument)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<IActionResult> PreviewAsync( // API 方法；回傳統一格式或檔案
        [FromQuery] string documentId, CancellationToken cancellationToken) // 文件識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-303 下載目前版本。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("documents/download")]
    [RequireFunction(FunctionIds.DownloadDocument)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<IActionResult> DownloadAsync( // API 方法；回傳統一格式或檔案
        [FromQuery] string documentId, CancellationToken cancellationToken) // 文件識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-304 分享給指定群組，被分享的群組可再分享。建立前須呼叫 EnsureCanShareAsync。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("documents/shares/settings")]
    [RequireFunction(FunctionIds.CreateShare)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> CreateShareAsync( // API 方法；回傳統一格式
        [FromBody] CreateShareRequest request, CancellationToken cancellationToken) // 內容來自請求本文的 JSON
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-305 查詢分享紀錄。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("documents/shares/history")]
    [RequireFunction(FunctionIds.GetShareHistory)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> GetShareHistoryAsync( // API 方法；回傳統一格式
        [FromQuery] string documentId, CancellationToken cancellationToken) // 文件識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-306 撤銷分享。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("delete")]
    [RequireFunction(FunctionIds.RevokeShare)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> RevokeShareAsync( // API 方法；回傳統一格式
        [FromBody] RevokeShareRequest request, CancellationToken cancellationToken) // 內容來自請求本文的 JSON
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }
}
