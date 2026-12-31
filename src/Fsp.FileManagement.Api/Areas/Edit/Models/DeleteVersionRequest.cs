// ============================================================================
// 檔案：DeleteVersionRequest.cs
// 用途：刪除指定版本時，前端送來的資料格式
// 說明：同時需要文件識別碼與版本號，才能確定要刪除哪一個版本
// 使用：EditController
// 注意：實作時一定要使用 VersionNumber，否則可能誤刪整份文件
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Edit.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 刪除指定版本的請求。
/// </summary>
/// <param name="DocumentId">文件識別碼。</param>
/// <param name="VersionNumber">要刪除的版本號。</param>
public sealed record DeleteVersionRequest(string DocumentId, int VersionNumber);
