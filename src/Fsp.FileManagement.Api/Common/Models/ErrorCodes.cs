// ============================================================================
// 檔案：ErrorCodes.cs
// 用途：集中定義錯誤代碼
// 說明：前端依代碼決定顯示的文字，因此不使用中文訊息判斷
// 使用：AppException 與例外處理；前端對應 alertMessages.ts
// 注意：新增代碼時，前端的訊息對照表要一起新增
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 跨 Area 共用的錯誤代碼。
/// </summary>
public static class ErrorCodes
{
    /// <summary>輸入資料有誤。</summary>
    public const string Validation = "VALIDATION_ERROR";

    /// <summary>尚未登入。</summary>
    public const string Unauthenticated = "UNAUTHENTICATED";

    /// <summary>沒有權限。</summary>
    public const string Forbidden = "FORBIDDEN";

    /// <summary>查無資料。</summary>
    public const string NotFound = "NOT_FOUND";

    /// <summary>功能尚未實作。</summary>
    public const string NotImplemented = "NOT_IMPLEMENTED";

    /// <summary>其他請求失敗。</summary>
    public const string RequestFailed = "REQUEST_FAILED";

    /// <summary>未預期的系統錯誤。</summary>
    public const string Unexpected = "UNEXPECTED_ERROR";
}
