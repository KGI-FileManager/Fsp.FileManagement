// ============================================================================
// 檔案：ApiResponse.cs
// 用途：所有 API 的統一回應格式，以及建立回應的方法
// 說明：成功使用 ApiResponse.Ok，失敗由例外處理自動產生
// 使用：所有 Controller；前端對應 api/types.ts
// 注意：修改欄位會影響整個前端，須先通知全組
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 供 Web 層統一補上追蹤碼的回應介面。
/// </summary>
public interface IApiResponse
{
    /// <summary>取得或設定追蹤碼。</summary>
    string TraceId { get; set; }
}

/// <summary>
/// 所有 API 的統一回應格式（檔案串流除外）。
/// </summary>
/// <typeparam name="T">回應資料型別。</typeparam>
public sealed class ApiResponse<T> : IApiResponse
{
    /// <summary>取得是否成功。</summary>
    public bool Success { get; init; }

    /// <summary>取得錯誤代碼；成功時為空字串。前端以此對應提示文案。</summary>
    public string ErrorCode { get; init; } = string.Empty;

    /// <summary>取得可安全顯示的訊息。</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>取得回應資料。</summary>
    public T? Data { get; init; }

    /// <summary>取得欄位錯誤；沒有欄位錯誤時為 null。</summary>
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; init; }

    /// <inheritdoc />
    public string TraceId { get; set; } = string.Empty;
}

/// <summary>
/// 建立統一回應的工廠方法。
/// </summary>
public static class ApiResponse
{
    /// <summary>建立成功回應。</summary>
    /// <typeparam name="T">回應資料型別。</typeparam>
    /// <param name="data">回應資料。</param>
    /// <returns>成功回應。</returns>
    public static ApiResponse<T> Ok<T>(T data)
    {
        return new ApiResponse<T> { Success = true, Data = data }; // 成功時只需要填入資料
    }

    /// <summary>建立失敗回應。</summary>
    /// <param name="errorCode">錯誤代碼。</param>
    /// <param name="message">可安全顯示的訊息。</param>
    /// <param name="fieldErrors">欄位錯誤。</param>
    /// <returns>失敗回應。</returns>
    public static ApiResponse<object> Fail(
        // 錯誤代碼、訊息與欄位錯誤；欄位錯誤可以省略
        string errorCode, string message, IReadOnlyDictionary<string, string[]>? fieldErrors = null)
    {
        // 失敗時沒有資料；Success 預設為 false
        return new ApiResponse<object> { ErrorCode = errorCode, Message = message, FieldErrors = fieldErrors };
    }
}
