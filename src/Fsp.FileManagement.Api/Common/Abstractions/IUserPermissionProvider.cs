// ============================================================================
// 檔案：IUserPermissionProvider.cs
// 用途：使用者權限的來源介面，是本系統與權限系統的唯一接點
// 說明：只要新的權限系統能提供相同內容，其他程式就不需要修改
// 使用：DevAuthHandler 與 MeController
// 注意：更換權限系統時，新增一個實作並替換註冊
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 使用者權限來源，是本系統與權限系統之間唯一的接點。
/// 目前由 Permission Area 實作；改接整合後的權限系統時，換掉此介面的實作即可。
/// </summary>
public interface IUserPermissionProvider
{
    /// <summary>取得使用者身分與可用功能。</summary>
    /// <param name="userId">員工代號。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>使用者權限。</returns>
    /// <exception cref="AppException">帳號不存在或已離職（403）時擲回。</exception>
    Task<UserPermission> GetAsync(string userId, CancellationToken cancellationToken = default);
}
