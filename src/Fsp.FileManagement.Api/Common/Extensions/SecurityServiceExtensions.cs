// ============================================================================
// 檔案：SecurityServiceExtensions.cs
// 用途：註冊登入方式、功能權限檢查與文件權限檢查
// 說明：目前只有開發用的測試登入，因此非開發環境會刻意無法啟動
// 使用：Program.cs 呼叫 AddAppSecurity
// 注意：完成正式登入時修改這個檔案，並產生相同的 Claim
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Repository; // 後端共用的資料存取
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Fsp.FileManagement.Api.Common.Services; // 後端共用的商業邏輯
using Microsoft.AspNetCore.Authentication; // 登入驗證功能
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能

namespace Fsp.FileManagement.Api.Common.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 登入、功能權限檢查與文件權限檢查註冊。
/// </summary>
public static class SecurityServiceExtensions
{
    /// <summary>註冊安全機制；權限資料另由 <see cref="IUserPermissionProvider"/> 的實作提供。</summary>
    /// <param name="services">服務集合。</param>
    /// <param name="configuration">組態。</param>
    /// <param name="environment">執行環境。</param>
    /// <returns>服務集合。</returns>
    /// <exception cref="InvalidOperationException">非開發環境且尚未設定正式登入機制時擲回。</exception>
    public static IServiceCollection AddAppSecurity(
        // this 代表擴充方法；另外需要設定與執行環境
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        // 正式登入方式定案前，刻意不讓非開發環境啟動，避免測試帳號被用於正式環境。
        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException("尚未設定正式登入機制，請先於 AddAppSecurity 完成設定。"); // 啟動失敗並說明原因
        }

        services.Configure<DevAuthOptions>(configuration.GetSection(DevAuthOptions.SectionName)); // 讀取測試登入的設定
        services.AddAuthentication(DevAuthHandler.SchemeName) // 指定預設的登入方式
            .AddScheme<AuthenticationSchemeOptions, DevAuthHandler>(DevAuthHandler.SchemeName, null); // 註冊測試登入的處理程式

        // 沒有標示權限的端點一律要求登入。
        services.AddAuthorization(options =>
            // 沒有另外設定的 API，預設都要登入
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        services.AddSingleton<IAuthorizationHandler, RequireFunctionHandler>(); // 註冊功能編號的檢查程式

        services.AddHttpContextAccessor(); // 讓一般類別也能取得目前的請求
        services.AddScoped<ICurrentUser, ClaimsCurrentUser>(); // 註冊目前登入者；每次請求各自一份
        services.AddScoped<IDocumentAccessRepository, DocumentAccessRepository>(); // 註冊文件權限的資料存取
        services.AddScoped<IDocumentAccessService, DocumentAccessService>(); // 註冊文件權限的判斷規則
        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }
}
