// ============================================================================
// 檔案：PermissionServiceExtensions.cs
// 用途：註冊權限來源，並決定從資料庫或設定檔讀取
// 說明：這是權限系統可以抽換的關鍵：其他程式只認得 IUserPermissionProvider
// 使用：Program.cs 呼叫 AddPermissionArea
// 注意：更換權限系統時，另寫一個註冊方法取代這一個
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 權限（人員四）的介面
using Fsp.FileManagement.Api.Areas.Permission.Configuration; // 權限（人員四）的設定類別
using Fsp.FileManagement.Api.Areas.Permission.Repository; // 權限（人員四）的資料存取
using Fsp.FileManagement.Api.Areas.Permission.Services; // 權限（人員四）的商業邏輯
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面

namespace Fsp.FileManagement.Api.Areas.Permission.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 權限來源服務註冊。改接整合後的權限系統時，以新的註冊方法取代此方法。
/// </summary>
public static class PermissionServiceExtensions
{
    /// <summary>註冊以 FSP_CORE 為來源的使用者權限。</summary>
    /// <param name="services">服務集合。</param>
    /// <param name="configuration">組態。</param>
    /// <param name="environment">執行環境。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddPermissionArea(
        // this 代表擴充方法；另外需要設定與執行環境
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        IConfigurationSection section = configuration.GetSection(PermissionOptions.SectionName); // 取得 Permission 這一段設定
        services.Configure<PermissionOptions>(section); // 讓程式可用 IOptions<PermissionOptions> 讀取設定
        services.AddScoped<IUserPermissionProvider, UserPermissionService>(); // 註冊權限來源；其他程式只認得介面，因此可以更換

        // 測試帳號只允許在開發環境使用。
        bool useDatabase = section.GetValue(nameof(PermissionOptions.UseDatabase), true);
        if (useDatabase || !environment.IsDevelopment()) // 設定為使用資料庫，或不是開發環境
        {
            services.AddScoped<IUserProfileRepository, UserProfileRepository>(); // 從資料庫讀取人員與群組
        }
        else // 其他情況
        {
            services.AddScoped<IUserProfileRepository, DevUserProfileRepository>(); // 從設定檔讀取測試帳號，不需要資料庫
        }

        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }
}
