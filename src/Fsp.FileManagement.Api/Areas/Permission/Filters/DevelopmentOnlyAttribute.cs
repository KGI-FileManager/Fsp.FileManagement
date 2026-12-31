// ============================================================================
// 檔案：DevelopmentOnlyAttribute.cs
// 用途：讓標示的 Controller 只能在開發環境使用
// 說明：在 API 執行之前檢查環境，不是開發環境就回傳 404
// 使用：GrantsController
// 注意：不可用來取代權限檢查，它只判斷環境
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Mvc.Filters; // 篩選器：在 API 執行前後加入處理

namespace Fsp.FileManagement.Api.Areas.Permission.Filters; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 標示只在開發環境開放的 API；其他環境一律回傳 404。
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
// Attribute 讓它可用 [ ] 標示；IResourceFilter 讓它在 API 執行前檢查
public sealed class DevelopmentOnlyAttribute : Attribute, IResourceFilter
{
    /// <inheritdoc />
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        // 取得目前的執行環境
        IHostEnvironment environment = context.HttpContext.RequestServices.GetRequiredService<IHostEnvironment>();
        if (!environment.IsDevelopment()) // 不是開發環境
        {
            throw AppException.NotFound("查無此 API"); // 回傳 404，讓外部無法得知這支 API 存在
        }
    }

    /// <inheritdoc />
    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        // 執行後不需處理。
    }
}
