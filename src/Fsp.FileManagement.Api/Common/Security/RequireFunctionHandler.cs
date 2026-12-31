// ============================================================================
// 檔案：RequireFunctionHandler.cs
// 用途：檢查登入者是否具有 API 要求的功能
// 說明：比對登入身分中的功能編號，符合就放行
// 使用：呼叫有標示 RequireFunction 的 API 時，由 .NET 自動執行
// 注意：沒有呼叫 Succeed 就代表不通過，會自動回傳 403
// ============================================================================

using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 檢查登入者是否具有 <see cref="RequireFunctionAttribute"/> 指定的功能。
/// </summary>
public sealed class RequireFunctionHandler : AuthorizationHandler<RequireFunctionAttribute>
{
    /// <inheritdoc />
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, RequireFunctionAttribute requirement) // 目前的登入資訊，以及 API 要求的功能
    {
        // 登入者具有 API 要求的功能編號
        if (context.User.HasClaim(AppClaimTypes.Function, AppClaimTypes.ToFunctionValue(requirement.FunctionId)))
        {
            context.Succeed(requirement); // 標記為通過；沒有執行到這行就會回傳 403
        }

        return Task.CompletedTask; // 沒有需要等待的工作
    }
}
