// ============================================================================
// 檔案：IDocumentAccessRepository.cs
// 用途：讀取文件權限資料的介面
// 說明：把「讀資料」和「判斷規則」分開，測試規則時不需要資料庫
// 使用：DocumentAccessService
// 注意：實作在 Common/Repository/DocumentAccessRepository.cs
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 文件權限資料存取。
/// </summary>
public interface IDocumentAccessRepository
{
    /// <summary>取得判斷權限所需的資料。</summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="groupNumbers">所屬群組編號，用於查詢分享。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>權限資料；文件不存在或已刪除時為 null。</returns>
    Task<DocumentAccessFacts?> FindAsync(
        // 文件識別碼、群組編號與取消標記
        string documentId, IReadOnlyCollection<string> groupNumbers, CancellationToken cancellationToken = default);
}
