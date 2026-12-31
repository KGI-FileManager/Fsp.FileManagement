// ============================================================================
// 檔案：WebServiceExtensions.cs
// 用途：註冊 Controller 與統一的回應、錯誤處理
// 說明：包含三種情況：輸入格式錯誤、程式例外、沒有內容的 401／403／404
// 使用：Program.cs
// 注意：所有 API 的回應格式都由這裡統一，各組員不需要自行處理
// ============================================================================

using System.Text.Json; // JSON 名稱規則
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Filters; // 後端共用的篩選器
using Fsp.FileManagement.Api.Common.Middlewares; // 後端共用的中介軟體
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Common.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// Web 層統一回應、錯誤處理與追蹤設定。
/// </summary>
public static class WebServiceExtensions
{
    /// <summary>註冊 Controller、統一回應與錯誤處理。</summary>
    /// <param name="services">服務集合。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddWebDefaults(this IServiceCollection services)
    {
        services.AddScoped<RequestContext>(); // 註冊追蹤資訊；每次請求各自一份
        // 透過介面取得時，使用同一份追蹤資訊
        services.AddScoped<IRequestContext>(provider => provider.GetRequiredService<RequestContext>());
        services.AddControllers(options => options.Filters.Add<TraceIdResultFilter>()); // 註冊 Controller，並替所有回應補上追蹤碼
        services.AddProblemDetails(); // UseExceptionHandler 需要的預設服務
        services.AddExceptionHandler<ApiExceptionHandler>(); // 註冊統一的例外處理程式

        services.Configure<ApiBehaviorOptions>(options => // 調整 API 的預設行為
        {
            options.InvalidModelStateResponseFactory = context => // 輸入格式錯誤時，改用自己的回應格式
            {
                Dictionary<string, string[]> fieldErrors = context.ModelState // 把格式錯誤整理成「欄位 → 訊息清單」
                    .Where(item => item.Value is { Errors.Count: > 0 }) // 只取出有錯誤的欄位
                    .ToDictionary( // 轉成欄位與訊息的對應
                        item => JsonNamingPolicy.CamelCase.ConvertName(item.Key), // 欄位名稱轉成小寫開頭，與前端一致
                        item => item.Value!.Errors.Select(error => error.ErrorMessage).ToArray()); // 取出這個欄位的所有訊息
                return new BadRequestObjectResult( // 回傳 400
                    ApiResponse.Fail(ErrorCodes.Validation, "輸入資料有誤", fieldErrors)); // 使用統一的失敗格式
            };
        });
        return services; // 回傳服務集合，讓呼叫端可以繼續串接
    }

    /// <summary>啟用追蹤標頭處理，須放在最前面。</summary>
    /// <param name="app">應用程式。</param>
    public static void UseRequestContext(this WebApplication app)
    {
        app.UseMiddleware<RequestContextMiddleware>(); // 啟用追蹤碼處理
    }

    /// <summary>為 401、403、404 等沒有內容的回應補上統一格式。</summary>
    /// <param name="app">應用程式。</param>
    public static void UseUnifiedStatusCodes(this WebApplication app)
    {
        app.UseStatusCodePages(async context => // 回應沒有內容時執行
        {
            HttpContext httpContext = context.HttpContext; // 取得目前的請求與回應
            int statusCode = httpContext.Response.StatusCode; // 取得回應的狀態碼

            ApiResponse<object> response = statusCode switch // 依狀態碼決定訊息
            {
                401 => ApiResponse.Fail(ErrorCodes.Unauthenticated, "請先登入"), // 尚未登入
                403 => ApiResponse.Fail(ErrorCodes.Forbidden, "沒有執行此操作的權限"), // 已登入但沒有權限
                404 => ApiResponse.Fail(ErrorCodes.NotFound, "查無此 API"), // 網址不存在
                _ => ApiResponse.Fail(ErrorCodes.RequestFailed, $"請求失敗（{statusCode}）") // 其他狀態碼
            };
            response.TraceId = httpContext.RequestServices.GetRequiredService<IRequestContext>().TraceId; // 填入這次請求的追蹤碼
            await httpContext.Response.WriteAsJsonAsync(response); // 以 JSON 送出
        });
    }
}
