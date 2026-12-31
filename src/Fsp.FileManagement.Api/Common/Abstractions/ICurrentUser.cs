// ============================================================================
// 檔案：ICurrentUser.cs
// 用途：目前登入者的介面：員工代號、部門、群組與功能
// 說明：讓 Service 不必認識 HttpContext，測試時可以換成替身
// 使用：各 Area 的 Service 與 DocumentAccessService
// 注意：實作在 Common/Security/ClaimsCurrentUser.cs
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 目前登入者。各 Area 只使用此介面，不直接讀取 HttpContext 或 FSP_CORE。
/// </summary>
public interface ICurrentUser
{
    /// <summary>取得員工代號。</summary>
    string UserId { get; }

    /// <summary>取得部門代號。</summary>
    string DepartmentId { get; }

    /// <summary>取得所屬群組編號。</summary>
    IReadOnlyCollection<string> GroupNumbers { get; }

    /// <summary>判斷是否具有指定功能。</summary>
    /// <param name="functionId">功能編號，見 <see cref="Security.FunctionIds"/>。</param>
    /// <returns>具有該功能時為 true。</returns>
    bool HasFunction(long functionId);
}
