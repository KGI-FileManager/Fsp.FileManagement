// ============================================================================
// 檔案：AppException.cs
// 用途：預期內的業務錯誤，例如沒有權限、查無資料
// 說明：Service 擲回後，由 ApiExceptionHandler 自動轉成對應的 HTTP 狀態碼
// 使用：所有 Service
// 注意：訊息會顯示給使用者，不可包含內部細節或個人資料
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 可預期的業務錯誤。由 Service 擲回，Web 層統一轉為 <see cref="ApiResponse{T}"/>。
/// </summary>
public sealed class AppException : Exception
{
    /// <summary>初始化 <see cref="AppException"/> 的新執行個體。</summary>
    /// <param name="statusCode">HTTP 狀態碼。</param>
    /// <param name="errorCode">錯誤代碼。</param>
    /// <param name="message">可安全顯示的訊息。</param>
    /// <param name="fieldErrors">欄位錯誤。</param>
    public AppException(
        int statusCode, string errorCode, string message, // HTTP 狀態碼、錯誤代碼與訊息
        IReadOnlyDictionary<string, string[]>? fieldErrors = null) // 各欄位的錯誤，可以省略
        : base(message) // 把訊息交給 Exception 父類別
    {
        StatusCode = statusCode; // 保存 HTTP 狀態碼
        ErrorCode = errorCode; // 保存錯誤代碼
        FieldErrors = fieldErrors; // 保存欄位錯誤
    }

    /// <summary>取得 HTTP 狀態碼。</summary>
    public int StatusCode { get; }

    /// <summary>取得錯誤代碼。</summary>
    public string ErrorCode { get; }

    /// <summary>取得欄位錯誤。</summary>
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; }

    /// <summary>建立輸入檢核錯誤（400）。</summary>
    /// <param name="message">訊息。</param>
    /// <param name="fieldErrors">欄位錯誤。</param>
    /// <returns>例外物件。</returns>
    public static AppException Validation(
        string message, IReadOnlyDictionary<string, string[]>? fieldErrors = null) // 訊息與欄位錯誤；欄位錯誤可以省略
    {
        return new AppException(400, ErrorCodes.Validation, message, fieldErrors); // 400 代表輸入的資料有問題
    }

    /// <summary>建立權限不足錯誤（403）。</summary>
    /// <param name="message">訊息。</param>
    /// <returns>例外物件。</returns>
    public static AppException Forbidden(string message = "沒有執行此操作的權限")
    {
        return new AppException(403, ErrorCodes.Forbidden, message); // 403 代表已登入但沒有權限
    }

    /// <summary>建立查無資料錯誤（404）。</summary>
    /// <param name="message">訊息。</param>
    /// <returns>例外物件。</returns>
    public static AppException NotFound(string message = "查無資料")
    {
        return new AppException(404, ErrorCodes.NotFound, message); // 404 代表找不到資料
    }

    /// <summary>建立功能尚未實作錯誤（501），供起始專案的未完成端點使用。</summary>
    /// <param name="owner">負責人員。</param>
    /// <returns>例外物件。</returns>
    public static AppException NotImplemented(string owner)
    {
        return new AppException(501, ErrorCodes.NotImplemented, $"此功能尚未實作（負責：{owner}）"); // 501 代表功能尚未完成
    }
}
