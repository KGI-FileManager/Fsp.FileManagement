// ============================================================================
// 檔案：DevUserProfileRepository.cs
// 用途：從設定檔讀取測試帳號與測試群組，不需要資料庫
// 說明：讓組員在資料庫準備好之前就能開發
// 使用：設定 Permission:UseDatabase 為 false，而且是開發環境時使用
// 注意：測試帳號寫在 appsettings.filemanagement.Development.json
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 權限（人員四）的介面
using Fsp.FileManagement.Api.Areas.Permission.Configuration; // 權限（人員四）的設定類別
using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Areas.Permission.Repository; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 由組態讀取測試帳號與測試群組，僅供開發環境使用。
/// </summary>
public sealed class DevUserProfileRepository : IUserProfileRepository
{
    private readonly PermissionOptions _options; // 權限設定，包含測試帳號與測試群組

    /// <summary>初始化 <see cref="DevUserProfileRepository"/> 的新執行個體。</summary>
    /// <param name="options">權限來源組態。</param>
    public DevUserProfileRepository(IOptions<PermissionOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        _options = options.Value; // 取出設定值並保存
    }

    /// <inheritdoc />
    public Task<UserProfile?> FindAsync(string userId, CancellationToken cancellationToken = default)
    {
        // 依員工代號尋找測試帳號，找不到時為 null
        DevUser? user = _options.DevUsers.FirstOrDefault(item => item.UserId == userId);
        if (user is null) // 沒有這個帳號
        {
            return Task.FromResult<UserProfile?>(null); // 回傳 null，由 Service 決定如何處理
        }

        List<DevGroup> groups = _options.DevGroups // 找出這個帳號所屬的群組
            .Where(group => user.GroupNumbers.Contains(group.GroupNumber)) // 只留下群組編號相符的群組
            .ToList(); // 轉成清單

        return Task.FromResult<UserProfile?>(new UserProfile( // 組成使用者資料；不需要等待，直接包成 Task
            user.UserId, // 員工代號
            user.UserName, // 員工姓名
            user.DepartmentId, // 部門代號
            user.DepartmentName, // 部門名稱
            false, // 測試帳號一律視為在職
            // 只取出群組的編號、名稱與部門
            groups.Select(group => new UserGroup(group.GroupNumber, group.GroupName, group.DepartmentId)).ToList(),
            groups.SelectMany(group => group.FunctionIds).Distinct().ToList())); // 合併所有群組的功能編號，並去除重複
    }
}
