// ============================================================================
// 檔案：CommonServiceExtensions.cs
// 用途：註冊共用設定與工具：資料庫、檔案儲存、檔案檢核
// 說明：同時檢查必要設定，缺少時讓網站在啟動時就報錯
// 使用：Program.cs 呼叫 AddCommon
// 注意：新增共用工具時在這裡註冊，修改前先通知全組
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Database; // 後端共用的資料庫工具
using Fsp.FileManagement.Api.Common.Files; // 後端共用的檔案工具
using Microsoft.Extensions.Configuration; // 讀取設定檔
using Microsoft.Extensions.DependencyInjection; // 相依性注入：註冊服務

namespace Fsp.FileManagement.Api.Common.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 共用基礎設施註冊。
/// </summary>
public static class CommonServiceExtensions
{
    /// <summary>註冊資料庫、檔案儲存與檔案檢核；必要組態缺漏時於啟動階段失敗。</summary>
    /// <param name="services">服務集合。</param>
    /// <param name="configuration">組態。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddCommon(
        this IServiceCollection services, IConfiguration configuration) // this 代表擴充方法；另外需要設定
    {
        services.AddOptions<DatabaseOptions>() // 註冊資料庫設定
            .Bind(configuration.GetSection(DatabaseOptions.SectionName)) // 對應設定檔的 Database 節點
            // 連線字串不可空白
            .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString), "缺少組態 Database:ConnectionString")
            .ValidateOnStart(); // 啟動時就檢查；設定有誤時網站不會啟動
        services.AddOptions<FileStorageOptions>() // 註冊檔案儲存設定
            .Bind(configuration.GetSection(FileStorageOptions.SectionName)) // 對應設定檔的 FileStorage 節點
            .Validate(o => !string.IsNullOrWhiteSpace(o.RootPath), "缺少組態 FileStorage:RootPath") // 儲存位置不可空白
            .ValidateOnStart(); // 啟動時就檢查；設定有誤時網站不會啟動
        services.AddOptions<FileRuleOptions>() // 註冊上傳規則設定
            .Bind(configuration.GetSection(FileRuleOptions.SectionName)) // 對應設定檔的 FileRules 節點
            .Validate( // 檢查設定內容
                // 副檔名、單檔大小與檔案數都要設定
                o => o.AllowedExtensions.Length > 0 && o.MaxFileSizeBytes > 0 && o.MaxFileCount > 0,
                "組態 FileRules 不完整") // 檢查不通過時的訊息
            .Validate( // 檢查設定內容
                o => o.MaxTotalSizeBytes >= o.MaxFileSizeBytes, // 總容量至少要能放下一個最大的檔案
                "組態 FileRules:MaxTotalSizeBytes 不可小於 MaxFileSizeBytes") // 檢查不通過時的訊息
            .ValidateOnStart(); // 啟動時就檢查；設定有誤時網站不會啟動

        // 以下皆無狀態且執行緒安全，因此使用 Singleton。
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddSingleton<ISqlFileReader, SqlFileReader>(); // 註冊 SQL 檔案讀取工具
        services.AddSingleton<IFileStorage, LocalFileStorage>(); // 註冊檔案儲存工具；改用其他儲存方式時只換這一行
        services.AddSingleton<IFileValidator, FileValidator>(); // 註冊單檔檢核工具
        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }
}
