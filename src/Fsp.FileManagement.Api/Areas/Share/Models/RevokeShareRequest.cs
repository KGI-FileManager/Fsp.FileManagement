// ============================================================================
// 檔案：RevokeShareRequest.cs
// 用途：撤銷分享時，前端送來的資料格式
// 說明：只需要分享紀錄的識別碼
// 使用：ShareController
// 注意：撤銷是更新 is_deleted，不是刪除資料
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Share.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 撤銷分享請求。
/// </summary>
/// <param name="ShareId">分享紀錄識別碼。</param>
public sealed record RevokeShareRequest(string ShareId);
