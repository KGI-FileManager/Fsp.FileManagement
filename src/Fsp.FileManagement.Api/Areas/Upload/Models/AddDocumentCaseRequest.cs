// ============================================================================
// 檔案：AddDocumentCaseRequest.cs
// 用途：新增案件關聯時，前端送來的資料格式
// 說明：使用 record：建立後不可修改，適合單純傳遞資料
// 使用：UploadController 與 AddDocumentCaseRequestValidator
// 注意：欄位增減時，要同步調整檢核器與規格書
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Upload.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 既有文件新增案件關聯的請求。
/// </summary>
/// <param name="DocumentId">文件識別碼。</param>
/// <param name="BusinessType">業務種類。</param>
/// <param name="BusinessNumber">業務流水號。</param>
public sealed record AddDocumentCaseRequest(string DocumentId, string BusinessType, string BusinessNumber);
