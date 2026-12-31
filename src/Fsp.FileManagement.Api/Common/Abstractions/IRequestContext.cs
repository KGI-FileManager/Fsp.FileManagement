// ============================================================================
// 檔案：IRequestContext.cs
// 用途：本次請求的追蹤碼與防重複識別碼
// 說明：由中介軟體填入，Service 只負責讀取
// 使用：上傳功能使用 IdempotencyKey；回應與日誌使用 TraceId
// 注意：同一次操作重試時，前端會送出相同的 IdempotencyKey
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 本次請求的追蹤資訊。前端未提供標頭時由伺服器產生。
/// </summary>
public interface IRequestContext
{
    /// <summary>取得 X-Trace-Id。</summary>
    string TraceId { get; }

    /// <summary>取得 Idempotency-Key，供上傳等異動操作防止重複送出。</summary>
    string IdempotencyKey { get; }
}
