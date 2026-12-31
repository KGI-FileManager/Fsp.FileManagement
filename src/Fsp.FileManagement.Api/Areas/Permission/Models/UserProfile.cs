// ============================================================================
// 檔案：UserProfile.cs
// 用途：從資料來源讀出的使用者資料，比對外格式多了是否離職
// 說明：只在 Permission 內部使用，不直接回傳給前端
// 使用：Repository 建立，UserPermissionService 使用
// 注意：對外格式請修改 UserPermission 或 MeResponse
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Areas.Permission.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 由資料來源讀出的使用者資料。
/// </summary>
/// <param name="UserId">員工代號。</param>
/// <param name="UserName">員工姓名。</param>
/// <param name="DepartmentId">部門代號。</param>
/// <param name="DepartmentName">部門名稱。</param>
/// <param name="IsResigned">是否已離職。</param>
/// <param name="Groups">所屬群組。</param>
/// <param name="FunctionIds">群組可用的功能編號。</param>
public sealed record UserProfile(
    string UserId, // 員工代號
    string UserName, // 員工姓名
    string DepartmentId, // 部門代號
    string DepartmentName, // 部門名稱
    bool IsResigned, // 是否已離職
    IReadOnlyList<UserGroup> Groups, // 所屬群組
    IReadOnlyList<long> FunctionIds); // 可用的功能編號
