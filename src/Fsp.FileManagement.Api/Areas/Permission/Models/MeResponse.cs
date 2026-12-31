// ============================================================================
// 檔案：MeResponse.cs
// 用途：GET /api/me 回傳給前端的格式
// 說明：只包含畫面需要的資料
// 使用：MeController 建立，前端 session.ts 接收
// 注意：欄位增減時，前端的 Me 型別要一起修改
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Areas.Permission.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 目前身分回應。
/// </summary>
/// <param name="UserId">員工代號。</param>
/// <param name="UserName">員工姓名。</param>
/// <param name="DepartmentId">部門代號。</param>
/// <param name="DepartmentName">部門名稱。</param>
/// <param name="Groups">所屬群組。</param>
/// <param name="FunctionIds">可用功能編號。</param>
public sealed record MeResponse(
    string UserId, // 員工代號
    string UserName, // 員工姓名
    string DepartmentId, // 部門代號
    string DepartmentName, // 部門名稱
    IReadOnlyList<UserGroup> Groups, // 所屬群組
    IReadOnlyList<long> FunctionIds); // 可用的功能編號
