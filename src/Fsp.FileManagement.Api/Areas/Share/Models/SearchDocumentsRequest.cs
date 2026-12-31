// ============================================================================
// 檔案：SearchDocumentsRequest.cs
// 用途：查詢文件清單的條件與分頁
// 說明：條件都可以不填；內容來自網址，因此使用一般類別並提供預設值
// 使用：ShareController
// 注意：後端要限制每頁筆數上限，避免一次查詢過多資料
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Share.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 文件清單查詢條件；日期為當地時區。
/// </summary>
public sealed class SearchDocumentsRequest
{
    /// <summary>取得或設定文件名稱關鍵字。</summary>
    public string? Name { get; set; }

    /// <summary>取得或設定建立日期起日。</summary>
    public DateOnly? CreatedFrom { get; set; }

    /// <summary>取得或設定建立日期迄日。</summary>
    public DateOnly? CreatedTo { get; set; }

    /// <summary>取得或設定業務種類。</summary>
    public string? BusinessType { get; set; }

    /// <summary>取得或設定業務流水號。</summary>
    public string? BusinessNumber { get; set; }

    /// <summary>取得或設定頁碼，由 1 起算。</summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>取得或設定每頁筆數。</summary>
    public int PageSize { get; set; } = 20;
}
