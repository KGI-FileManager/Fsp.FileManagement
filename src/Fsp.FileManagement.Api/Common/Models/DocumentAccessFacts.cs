// ============================================================================
// 檔案：DocumentAccessFacts.cs
// 用途：判斷文件權限需要的資料：擁有者、部門與有效分享
// 說明：只存放事實，不包含判斷結果
// 使用：DocumentAccessRepository 建立，DocumentAccessService 使用
// 注意：規則需要新資料時，SQL、Repository 與這裡要一起修改
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 判斷文件權限所需的資料。
/// </summary>
/// <param name="OwnerId">文件擁有者。</param>
/// <param name="DepartmentId">文件所屬部門。</param>
/// <param name="Shares">分享給目前使用者所屬群組，且未撤銷、未逾期的分享。</param>
public sealed record DocumentAccessFacts(
    string OwnerId, string DepartmentId, IReadOnlyList<EffectiveShare> Shares); // 各欄位的意義見上方的 param 說明
