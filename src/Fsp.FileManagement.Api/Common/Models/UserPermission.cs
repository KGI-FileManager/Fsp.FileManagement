// ============================================================================
// 檔案：UserPermission.cs
// 用途：使用者的身分與可用功能
// 說明：是權限系統提供給本系統的標準格式
// 使用：IUserPermissionProvider 回傳，登入時轉成 Claim
// 注意：更換權限系統時，新系統的資料要轉成這個格式
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 使用者身分與可用功能。
/// </summary>
/// <param name="UserId">員工代號。</param>
/// <param name="UserName">員工姓名。</param>
/// <param name="DepartmentId">部門代號。</param>
/// <param name="DepartmentName">部門名稱。</param>
/// <param name="Groups">所屬群組；編號用於判斷分享。</param>
/// <param name="FunctionIds">所屬群組可用的功能編號（functions.id）。</param>
public sealed record UserPermission(
    string UserId, // 員工代號
    string UserName, // 員工姓名
    string DepartmentId, // 部門代號
    string DepartmentName, // 部門名稱
    IReadOnlyList<UserGroup> Groups, // 所屬群組
    IReadOnlyList<long> FunctionIds); // 可用的功能編號
