// ============================================================================
// 檔案：ShareServiceExtensions.cs
// 用途：註冊人員三的 Service、Repository 與檢核器
// 說明：目前沒有內容，完成功能後在 return 之前加入註冊
// 使用：Program.cs 呼叫 AddShareArea
// 注意：寫法參考 UploadServiceExtensions.cs
// ============================================================================

using Microsoft.Extensions.DependencyInjection; // 相依性注入：註冊服務

namespace Fsp.FileManagement.Api.Areas.Share.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 查詢與分享服務註冊。
/// </summary>
public static class ShareServiceExtensions
{
    /// <summary>註冊查詢與分享的 Service、Repository 與檢核器。</summary>
    /// <param name="services">服務集合。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddShareArea(this IServiceCollection services)
    {
        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }
}
