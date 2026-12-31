// ============================================================================
// 檔案：ApiExceptionHandler.cs
// 用途：集中處理所有例外，轉成統一的錯誤格式
// 說明：AppException 是預期內的錯誤，直接回傳訊息；其他例外寫入日誌，只回傳一般訊息
// 使用：由 UseExceptionHandler 自動呼叫
// 注意：各組員不需要在 Controller 寫 try／catch，直接擲回 AppException 即可
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Diagnostics; // 例外處理功能

namespace Fsp.FileManagement.Api.Common.Middlewares; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 將 API 例外統一轉為 <see cref="ApiResponse{T}"/>。
/// </summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger; // 寫入日誌的工具

    /// <summary>初始化 <see cref="ApiExceptionHandler"/> 的新執行個體。</summary>
    /// <param name="logger">日誌記錄服務。</param>
    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken) // 目前的請求、發生的例外與取消標記
    {
        ApiResponse<object> response; // 準備要回傳的內容
        if (exception is AppException appException) // 預期內的業務錯誤，例如沒有權限
        {
            httpContext.Response.StatusCode = appException.StatusCode; // 使用例外指定的狀態碼
            // 使用例外的錯誤代碼與訊息
            response = ApiResponse.Fail(appException.ErrorCode, appException.Message, appException.FieldErrors);
        }
        else // 其他情況
        {
            // 原始錯誤只寫入日誌，不回傳前端。
            _logger.LogError(exception, "API 發生未預期的錯誤");
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError; // 未預期的錯誤一律回傳 500
            response = ApiResponse.Fail(ErrorCodes.Unexpected, "系統發生錯誤，請稍後再試"); // 只回傳一般訊息，不透露內部細節
        }

        response.TraceId = httpContext.RequestServices.GetRequiredService<IRequestContext>().TraceId; // 填入這次請求的追蹤碼
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken); // 以 JSON 送出
        return true; // 允許
    }
}
