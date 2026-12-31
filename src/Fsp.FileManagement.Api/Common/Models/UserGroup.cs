// ============================================================================
// 檔案：UserGroup.cs
// 用途：使用者所屬群組的資料格式
// 說明：群組編號用於判斷分享，名稱只用於顯示
// 使用：UserPermission、UserProfile 與 MeResponse
// 注意：不可用群組名稱判斷權限
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 使用者所屬群組。
/// </summary>
/// <param name="GroupNumber">群組編號（groups.group_number），對外一律使用字串。</param>
/// <param name="GroupName">群組名稱，僅供顯示，不可用來判斷權限。</param>
/// <param name="DepartmentId">群組所屬部門。</param>
public sealed record UserGroup(string GroupNumber, string GroupName, string DepartmentId);
