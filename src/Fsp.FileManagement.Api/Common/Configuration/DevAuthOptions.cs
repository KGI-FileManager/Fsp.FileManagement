// ============================================================================
// 檔案：DevAuthOptions.cs
// 用途：對應設定檔 DevAuth 節點：預設的測試帳號
// 說明：尚未切換帳號時，使用這裡指定的帳號登入
// 使用：DevAuthHandler
// 注意：只在開發環境使用
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Configuration; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 開發環境測試登入組態。
/// </summary>
public sealed class DevAuthOptions
{
    /// <summary>組態節點名稱。</summary>
    public const string SectionName = "DevAuth";

    /// <summary>取得或設定未切換帳號時的預設員工代號。</summary>
    public string DefaultUserId { get; set; } = string.Empty;
}
