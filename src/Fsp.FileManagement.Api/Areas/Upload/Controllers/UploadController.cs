// ============================================================================
// 檔案：UploadController.cs
// 用途：人員一的 API 入口，共五支：多檔上傳、上傳規則、批次結果、查詢與新增案件關聯
// 說明：Controller 只做三件事：接收請求、呼叫 Service、包成統一格式回傳，不在這裡寫商業邏輯
// 使用：前端 uploadApi.ts 與 Swagger
// 注意：上傳規則已完成；多檔上傳與新增案件關聯已有檢核，其餘待實作。網址須與規格書一致，否則架構測試會失敗
// ============================================================================

using Fsp.FileManagement.Api.Areas.Upload.Abstractions; // 上傳（人員一）的介面
using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Areas.Upload.Controllers; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 文件上傳與檔案儲存 API。
/// </summary>
[Area("Upload")]
[ApiController] // 啟用 API 專用行為，例如自動檢查輸入格式
[Route("api/upload")] // 這個 Controller 的共同網址：/api/upload
[Authorize] // 必須登入才能使用這個 Controller
public sealed class UploadController : ControllerBase // ControllerBase 提供 API 常用的功能
{
    private const string Owner = "人員一"; // 負責人員，用於「尚未實作」的訊息

    private readonly IUploadService _uploadService; // 上傳 Service；Controller 只呼叫它，不自己處理邏輯

    /// <summary>初始化 <see cref="UploadController"/> 的新執行個體。</summary>
    /// <param name="uploadService">文件上傳服務。</param>
    public UploadController(IUploadService uploadService)
    {
        // 保存注入的物件；沒有提供時立即報錯
        _uploadService = uploadService ?? throw new ArgumentNullException(nameof(uploadService));
    }

    /// <summary>sd-api-102 取得上傳規則（已完成）。</summary>
    /// <returns>上傳規則。</returns>
    [HttpGet("documents/upload-rules/query")]
    [RequireFunction(FunctionIds.GetUploadRules)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public ApiResponse<UploadRulesResponse> GetRules() // API 方法；回傳統一格式
    {
        return ApiResponse.Ok(_uploadService.GetRules()); // 呼叫 Service 取得規則，並包成統一回應格式
    }

    /// <summary>sd-api-101 多檔上傳。整批成立或整批失敗；失敗時 Rollback 並刪除本批已存的實體檔。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("documents/post")]
    [RequireFunction(FunctionIds.UploadDocuments)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public async Task<ApiResponse<object>> UploadAsync( // API 方法；回傳統一格式
        [FromForm] UploadDocumentsRequest request, CancellationToken cancellationToken) // 內容來自含檔案的表單
    {
        await _uploadService.UploadAsync(request, cancellationToken); // 交給 Service 檢核與處理；失敗時會擲回例外，不會執行下一行
        return ApiResponse.Ok<object>(new { FileCount = request.Files.Count }); // 回傳本次上傳的檔案數
    }

    /// <summary>sd-api-103 查詢批次上傳結果。</summary>
    /// <param name="batchId">批次識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("upload-batches/query")]
    [RequireFunction(FunctionIds.GetUploadBatch)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> GetBatchAsync( // API 方法；回傳統一格式
        [FromQuery] string batchId, CancellationToken cancellationToken) // 批次識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-104 查詢文件的案件關聯。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpGet("documents/query")]
    [RequireFunction(FunctionIds.GetDocumentCases)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public Task<ApiResponse<object>> GetCasesAsync( // API 方法；回傳統一格式
        [FromQuery] string documentId, CancellationToken cancellationToken) // 文件識別碼來自網址的查詢條件
    {
        throw AppException.NotImplemented(Owner); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <summary>sd-api-105 既有文件新增案件關聯。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>執行結果。</returns>
    [HttpPost("documents/update")]
    [RequireFunction(FunctionIds.AddDocumentCase)] // 必須具有這個功能編號才能呼叫，否則回傳 403
    public async Task<ApiResponse<object>> AddCaseAsync( // API 方法；回傳統一格式
        [FromBody] AddDocumentCaseRequest request, CancellationToken cancellationToken) // 內容來自請求本文的 JSON
    {
        // 交給 Service 檢核與處理；失敗時會擲回例外，不會執行下一行
        await _uploadService.AddCaseAsync(request, cancellationToken);
        return ApiResponse.Ok<object>(new { request.DocumentId }); // 回傳文件識別碼
    }
}
