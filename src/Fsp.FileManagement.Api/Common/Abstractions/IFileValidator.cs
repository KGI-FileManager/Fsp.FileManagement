// ============================================================================
// 檔案：IFileValidator.cs
// 用途：單一檔案的檢核介面：副檔名、大小與實際內容
// 說明：首次上傳與改版共用同一套規則
// 使用：人員一與人員二的 Service
// 注意：整批的檔案數與總容量由 UploadDocumentsRequestValidator 檢查
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 首次上傳與改版共用的檔案檢核：副檔名、大小與實際檔案類型。
/// </summary>
public interface IFileValidator
{
    /// <summary>檢核檔案。</summary>
    /// <param name="fileName">原始檔名。</param>
    /// <param name="content">可 Seek 的檔案內容，檢查後會回到開頭。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>錯誤訊息；通過時為 null。</returns>
    Task<string?> ValidateAsync(
        string fileName, Stream content, CancellationToken cancellationToken = default); // 檔名、檔案內容與取消標記
}
