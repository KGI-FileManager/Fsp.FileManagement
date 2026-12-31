// ============================================================================
// 檔案：TraceIdResultFilter.cs
// 用途：在回應送出前，自動填入追蹤碼
// 說明：各組員回傳 ApiResponse 時，不需要自己處理追蹤碼
// 使用：WebServiceExtensions 註冊後，所有 Controller 都會套用
// 注意：下載檔案不是統一格式，因此不會處理
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能
using Microsoft.AspNetCore.Mvc.Filters; // 篩選器：在 API 執行前後加入處理

namespace Fsp.FileManagement.Api.Common.Filters; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 為統一回應補上追蹤碼。
/// </summary>
public sealed class TraceIdResultFilter : IResultFilter
{
    private readonly IRequestContext _requestContext; // 本次請求的追蹤資訊

    /// <summary>初始化 <see cref="TraceIdResultFilter"/> 的新執行個體。</summary>
    /// <param name="requestContext">本次請求的追蹤資訊。</param>
    public TraceIdResultFilter(IRequestContext requestContext)
    {
        // 保存注入的物件；沒有提供時立即報錯
        _requestContext = requestContext ?? throw new ArgumentNullException(nameof(requestContext));
    }

    /// <inheritdoc />
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult { Value: IApiResponse response }) // 回應使用統一格式時才處理；下載檔案不需要
        {
            response.TraceId = _requestContext.TraceId; // 填入追蹤碼
        }
    }

    /// <inheritdoc />
    public void OnResultExecuted(ResultExecutedContext context)
    {
        // 回應送出後不需處理。
    }
}
