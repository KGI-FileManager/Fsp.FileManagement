// ============================================================================
// 檔案：AppClaimTypes.cs
// 用途：定義登入身分中使用的名稱：部門、群組、功能
// 說明：Claim 是登入後隨身攜帶的身分資料，每一項都有名稱與內容
// 使用：DevAuthHandler 寫入，ClaimsCurrentUser 與 RequireFunctionHandler 讀取
// 注意：更換登入方式時，只要產生相同名稱的 Claim，其他程式就不用修改
// ============================================================================

using System.Globalization; // 語系與格式

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 本系統使用的 Claim 名稱。更換登入方式時，只要發出相同 Claim 即可。
/// </summary>
public static class AppClaimTypes
{
    /// <summary>部門代號。</summary>
    public const string Department = "department";

    /// <summary>群組編號。</summary>
    public const string Group = "group";

    /// <summary>功能編號。</summary>
    public const string Function = "function";

    /// <summary>將功能編號轉為 Claim 值。</summary>
    /// <param name="functionId">功能編號。</param>
    /// <returns>Claim 值。</returns>
    public static string ToFunctionValue(long functionId)
    {
        return functionId.ToString(CultureInfo.InvariantCulture); // 固定格式轉成文字，不受電腦語系影響
    }
}
