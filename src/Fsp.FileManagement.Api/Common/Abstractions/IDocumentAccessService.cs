// ============================================================================
// 檔案：IDocumentAccessService.cs
// 用途：文件權限的介面，同時定義操作種類與清單可見範圍
// 說明：回答「這個人能不能對這份文件做這件事」，與功能權限分開
// 使用：所有會存取文件的 Service 都必須呼叫
// 注意：新增操作種類時，要同步修改 DocumentAccessService 的規則與測試
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 對單一文件的操作種類。
/// </summary>
public enum DocumentAction
{
    /// <summary>查看文件資料。</summary>
    View,

    /// <summary>預覽。</summary>
    Preview,

    /// <summary>下載。</summary>
    Download,

    /// <summary>新增案件關聯。</summary>
    LinkCase,

    /// <summary>上傳新版本。</summary>
    AddVersion,

    /// <summary>刪除指定版本。</summary>
    DeleteVersion,

    /// <summary>分享，包含被分享群組的再分享。</summary>
    Share
}

/// <summary>
/// 清單查詢的可見範圍：自己擁有、屬於自己部門，或有效分享給所屬群組的文件。
/// </summary>
/// <param name="UserId">員工代號。</param>
/// <param name="DepartmentId">部門代號。</param>
/// <param name="GroupNumbers">所屬群組編號。</param>
public sealed record DocumentAccessScope(
    string UserId, string DepartmentId, IReadOnlyCollection<string> GroupNumbers); // 各欄位的意義見上方的 param 說明

/// <summary>
/// 共用文件權限驗證。屬於檔案管理本身的規則，不隨權限系統抽換。
/// </summary>
public interface IDocumentAccessService
{
    /// <summary>確認目前使用者可對文件執行指定操作。</summary>
    /// <param name="documentId">文件識別碼（對外一律使用字串）。</param>
    /// <param name="action">操作種類。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>代表非同步作業的工作。</returns>
    /// <exception cref="AppException">無權限（403），或文件不存在、已刪除（404）時擲回。</exception>
    Task EnsureAllowedAsync(
        // 文件識別碼、操作種類與取消標記
        string documentId, DocumentAction action, CancellationToken cancellationToken = default);

    /// <summary>
    /// 確認目前使用者可建立或更新指定內容的分享。建立分享前必須呼叫此方法。
    /// 再分享時，授予的權限與期限不可超過自己取得的範圍。
    /// </summary>
    /// <param name="documentId">文件識別碼。</param>
    /// <param name="requested">要授予的權限與期限。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>代表非同步作業的工作。</returns>
    /// <exception cref="AppException">無權限（403），或文件不存在、已刪除（404）時擲回。</exception>
    Task EnsureCanShareAsync(
        // 文件識別碼、要授予的內容與取消標記
        string documentId, EffectiveShare requested, CancellationToken cancellationToken = default);

    /// <summary>取得清單查詢的可見範圍。</summary>
    /// <returns>可見範圍。</returns>
    DocumentAccessScope GetScope();
}
