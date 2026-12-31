// ============================================================================
// 檔案：EffectiveShare.cs
// 用途：一筆有效分享的內容：預覽、下載與期限
// 說明：同時用於「自己收到的分享」和「要授予別人的分享」
// 使用：DocumentAccessService 與人員三的分享功能
// 注意：ExpiresAt 為 null 代表不限期，不是已到期
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 一筆有效分享所授予的權限。
/// </summary>
/// <param name="CanPreview">是否可預覽。</param>
/// <param name="CanDownload">是否可下載。</param>
/// <param name="ExpiresAt">到期時間；null 表示不限期。</param>
public sealed record EffectiveShare(bool CanPreview, bool CanDownload, DateTime? ExpiresAt);
