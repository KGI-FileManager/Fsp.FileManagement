// ============================================================================
// 檔案：RequestContextMiddleware.cs
// 用途：讀取或產生追蹤碼與防重複識別碼
// 說明：每個請求都會最先經過這裡，並把追蹤碼加入日誌與回應標頭
// 使用：WebServiceExtensions 的 UseRequestContext
// 注意：會檢查標頭格式，避免有人送入偽造的日誌內容
// ============================================================================

using System.Text.RegularExpressions; // 正規表示式：檢查文字格式

namespace Fsp.FileManagement.Api.Common.Middlewares; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 處理 X-Trace-Id 與 Idempotency-Key；前端未提供或格式不符時由伺服器產生。
/// </summary>
public sealed class RequestContextMiddleware
{
    private const string TraceIdHeader = "X-Trace-Id"; // 追蹤碼的標頭名稱
    private const string IdempotencyKeyHeader = "Idempotency-Key"; // 防止重複送出的標頭名稱

    private readonly RequestDelegate _next; // 下一個處理步驟
    private readonly ILogger<RequestContextMiddleware> _logger; // 寫入日誌的工具

    /// <summary>初始化 <see cref="RequestContextMiddleware"/> 的新執行個體。</summary>
    /// <param name="next">下一個中介軟體。</param>
    /// <param name="logger">日誌記錄服務。</param>
    public RequestContextMiddleware(RequestDelegate next, ILogger<RequestContextMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next)); // 保存注入的物件；沒有提供時立即報錯
        _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <summary>執行中介軟體。</summary>
    /// <param name="httpContext">HTTP 內容。</param>
    /// <param name="requestContext">本次請求的追蹤資訊。</param>
    /// <returns>代表非同步作業的工作。</returns>
    public async Task InvokeAsync(HttpContext httpContext, RequestContext requestContext)
    {
        requestContext.TraceId = ReadOrCreate(httpContext, TraceIdHeader); // 讀取或產生追蹤碼
        requestContext.IdempotencyKey = ReadOrCreate(httpContext, IdempotencyKeyHeader); // 讀取或產生防重複識別碼

        httpContext.Response.OnStarting(() => // 在回應即將送出時執行
        {
            httpContext.Response.Headers[TraceIdHeader] = requestContext.TraceId; // 把追蹤碼放進回應標頭
            return Task.CompletedTask; // 沒有需要等待的工作
        });

        // 這個範圍內的所有日誌都會附上追蹤碼
        using (_logger.BeginScope(new Dictionary<string, object> { ["TraceId"] = requestContext.TraceId }))
        {
            await _next(httpContext); // 執行下一個步驟，直到 API 完成
        }
    }

    // 限制字元與長度，避免偽造日誌內容或超出資料表欄位。
    private static string ReadOrCreate(HttpContext httpContext, string headerName)
    {
        string value = httpContext.Request.Headers[headerName].ToString(); // 讀取前端送來的標頭
        // 格式正確就沿用，否則產生新的識別碼
        return Regex.IsMatch(value, @"\A[A-Za-z0-9_-]{1,100}\z") ? value : Guid.NewGuid().ToString("N");
    }
}
