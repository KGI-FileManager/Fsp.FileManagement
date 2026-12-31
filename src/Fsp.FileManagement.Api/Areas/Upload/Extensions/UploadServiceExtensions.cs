// ============================================================================
// 檔案：UploadServiceExtensions.cs
// 用途：註冊人員一的 Service、Repository 與檢核器
// 說明：.NET 需要先註冊，才知道介面要對應哪個類別，這個做法稱為相依性注入
// 使用：Program.cs 呼叫 AddUploadArea
// 注意：新增 Service 或 Repository 後，要在這裡加一行，否則執行時會出現 Unable to resolve service
// ============================================================================

using FluentValidation; // 輸入檢核套件
using Fsp.FileManagement.Api.Areas.Upload.Abstractions; // 上傳（人員一）的介面
using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Areas.Upload.Services; // 上傳（人員一）的商業邏輯
using Fsp.FileManagement.Api.Areas.Upload.Validators; // 上傳（人員一）的輸入檢核
using Microsoft.Extensions.DependencyInjection; // 相依性注入：註冊服務

namespace Fsp.FileManagement.Api.Areas.Upload.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 上傳服務註冊。
/// </summary>
public static class UploadServiceExtensions
{
    /// <summary>註冊上傳的 Service、Repository 與檢核器。</summary>
    /// <param name="services">服務集合。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddUploadArea(this IServiceCollection services)
    {
        // 註冊新增案件關聯的檢核器；沒有狀態，全站共用一份
        services.AddSingleton<IValidator<AddDocumentCaseRequest>, AddDocumentCaseRequestValidator>();
        // 註冊多檔上傳的檢核器；沒有狀態，全站共用一份
        services.AddSingleton<IValidator<UploadDocumentsRequest>, UploadDocumentsRequestValidator>();
        services.AddScoped<IUploadService, UploadService>(); // 註冊上傳 Service；每次請求建立一份
        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }
}
