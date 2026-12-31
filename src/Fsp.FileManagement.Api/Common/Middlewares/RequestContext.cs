// ============================================================================
// 檔案：RequestContext.cs
// 用途：存放本次請求的追蹤碼與防重複識別碼
// 說明：每個請求各自一份，互不影響
// 使用：RequestContextMiddleware 填入，其他程式透過 IRequestContext 讀取
// 注意：Service 不可直接使用這個類別，應使用介面
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面

namespace Fsp.FileManagement.Api.Common.Middlewares; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 每個請求一份的追蹤資訊，由 <see cref="RequestContextMiddleware"/> 填入。
/// </summary>
public sealed class RequestContext : IRequestContext
{
    /// <inheritdoc />
    public string TraceId { get; set; } = string.Empty;

    /// <inheritdoc />
    public string IdempotencyKey { get; set; } = string.Empty;
}
