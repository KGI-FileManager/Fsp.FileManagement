// ============================================================================
// 檔案：RequireFunctionAttribute.cs
// 用途：讓 API 可以標示「需要哪個功能」
// 說明：寫法為 [RequireFunction(FunctionIds.名稱)]，放在方法上方
// 使用：各 Controller
// 注意：只檢查功能權限；能不能碰某份文件，由 IDocumentAccessService 檢查
// ============================================================================

using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 標示 API 所需的功能。使用者所屬群組具有該功能才能呼叫，否則回傳 403。
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
// 繼承 AuthorizeAttribute，讓標示的 API 自動套用授權檢查
public sealed class RequireFunctionAttribute : AuthorizeAttribute, IAuthorizationRequirement, IAuthorizationRequirementData
{
    /// <summary>初始化 <see cref="RequireFunctionAttribute"/> 的新執行個體。</summary>
    /// <param name="functionId">功能編號，見 <see cref="FunctionIds"/>。</param>
    public RequireFunctionAttribute(long functionId)
    {
        FunctionId = functionId; // 保存這支 API 需要的功能編號
    }

    /// <summary>取得功能編號。</summary>
    public long FunctionId { get; }

    /// <inheritdoc />
    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return this; // 這個標示本身就是一項授權條件
    }
}
