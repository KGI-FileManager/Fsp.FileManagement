// ============================================================================
// 檔案：UserPermissionService.cs
// 用途：提供使用者的身分與可用功能，並擋下不存在或已離職的帳號
// 說明：實作 IUserPermissionProvider，是本系統與權限系統的唯一接點
// 使用：登入處理 DevAuthHandler 與 MeController
// 注意：日誌只記錄原因，不記錄個人資料
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 權限（人員四）的介面
using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Areas.Permission.Services; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 以 FSP_CORE 的人員、群組、群組功能與功能清單提供使用者權限。
/// </summary>
public sealed class UserPermissionService : IUserPermissionProvider
{
    private readonly IUserProfileRepository _repository; // 讀取使用者資料的介面
    private readonly ILogger<UserPermissionService> _logger; // 寫入日誌的工具

    /// <summary>初始化 <see cref="UserPermissionService"/> 的新執行個體。</summary>
    /// <param name="repository">使用者資料存取介面。</param>
    /// <param name="logger">日誌記錄服務。</param>
    public UserPermissionService(IUserProfileRepository repository, ILogger<UserPermissionService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository)); // 保存注入的物件；沒有提供時立即報錯
        _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <inheritdoc />
    public async Task<UserPermission> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        UserProfile? profile = await _repository.FindAsync(userId, cancellationToken); // 讀取使用者資料，不存在時為 null
        if (profile is null || profile.IsResigned) // 帳號不存在或已離職，都不可使用系統
        {
            // 記錄原因供管理者查詢；不記錄姓名等個人資料
            _logger.LogWarning("登入身分無法使用，原因：{Reason}", profile is null ? "帳號不存在" : "已離職");
            throw AppException.Forbidden("此帳號無法使用本系統"); // 對外只顯示同一個訊息，不透露實際原因
        }

        return new UserPermission( // 轉成共用格式；離職狀態不需要往外傳
            profile.UserId, profile.UserName, profile.DepartmentId, profile.DepartmentName, // 員工與部門資料
            profile.Groups, profile.FunctionIds); // 所屬群組與可用功能
    }
}
