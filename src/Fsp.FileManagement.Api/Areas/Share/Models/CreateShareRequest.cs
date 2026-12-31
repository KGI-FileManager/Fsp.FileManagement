// ============================================================================
// 檔案：CreateShareRequest.cs
// 用途：建立分享時，前端送來的資料格式
// 說明：分享對象是群組，不是個人
// 使用：ShareController
// 注意：建立前必須呼叫 EnsureCanShareAsync，避免授予超過自己的權限
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Share.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 建立分享請求。
/// </summary>
/// <param name="DocumentId">文件識別碼。</param>
/// <param name="GroupNumber">分享對象群組編號。</param>
/// <param name="CanPreview">是否可預覽。</param>
/// <param name="CanDownload">是否可下載。</param>
/// <param name="ExpiresAt">到期時間（當地時區）；null 表示不限期。</param>
public sealed record CreateShareRequest(
    // 各欄位的意義見上方的 param 說明
    string DocumentId, string GroupNumber, bool CanPreview, bool CanDownload, DateTime? ExpiresAt);
