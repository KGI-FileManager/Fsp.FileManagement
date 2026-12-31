// ============================================================================
// 檔案：UploadVersionRequest.cs
// 用途：上傳新版本時，前端送來的資料格式
// 說明：含有檔案，因此使用表單；一次只上傳一個檔案
// 使用：EditController
// 注意：屬性名稱須與前端 FormData 的欄位名稱相同
// ============================================================================

using Microsoft.AspNetCore.Http; // HTTP 請求與回應

namespace Fsp.FileManagement.Api.Areas.Edit.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 上傳新版本請求（multipart/form-data）。
/// </summary>
public sealed class UploadVersionRequest
{
    /// <summary>取得或設定文件識別碼。</summary>
    public string DocumentId { get; set; } = string.Empty;

    /// <summary>取得或設定新版檔案。</summary>
    public IFormFile File { get; set; } = null!;
}
