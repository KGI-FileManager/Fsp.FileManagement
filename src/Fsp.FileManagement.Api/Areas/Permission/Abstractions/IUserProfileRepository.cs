// ============================================================================
// 檔案：IUserProfileRepository.cs
// 用途：讀取使用者資料的介面
// 說明：有兩種實作：從資料庫讀取，或從設定檔讀取測試帳號
// 使用：UserPermissionService
// 注意：由 PermissionServiceExtensions 決定使用哪一種
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式

namespace Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 使用者身分資料存取。
/// </summary>
public interface IUserProfileRepository
{
    /// <summary>依員工代號取得身分資料。</summary>
    /// <param name="userId">員工代號。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>身分資料；不存在時為 null。</returns>
    Task<UserProfile?> FindAsync(string userId, CancellationToken cancellationToken = default);
}
