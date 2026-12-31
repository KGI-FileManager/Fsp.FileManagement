// ============================================================================
// 檔案：UploadDocumentsRequest.cs
// 用途：多檔上傳時，前端送來的資料格式
// 說明：因為含有檔案，使用 multipart/form-data 表單，所以是一般類別而不是 record
// 使用：UploadController 與 UploadDocumentsRequestValidator
// 注意：屬性名稱須與前端 FormData 的欄位名稱相同
// ============================================================================

using Microsoft.AspNetCore.Http; // HTTP 請求與回應

namespace Fsp.FileManagement.Api.Areas.Upload.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 多檔上傳請求（multipart/form-data）。
/// </summary>
public sealed class UploadDocumentsRequest
{
    /// <summary>取得或設定業務種類。</summary>
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>取得或設定業務流水號。</summary>
    public string BusinessNumber { get; set; } = string.Empty;

    /// <summary>取得或設定附件。</summary>
    public List<IFormFile> Files { get; set; } = [];
}
