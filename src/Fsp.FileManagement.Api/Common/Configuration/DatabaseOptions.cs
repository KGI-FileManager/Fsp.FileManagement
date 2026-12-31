// ============================================================================
// 檔案：DatabaseOptions.cs
// 用途：對應設定檔 Database 節點：資料庫連線字串
// 說明：啟動時會檢查是否有填寫
// 使用：SqlConnectionFactory
// 注意：含密碼的連線字串要用環境變數提供，不可寫進檔案
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Configuration; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 資料庫組態。
/// </summary>
public sealed class DatabaseOptions
{
    /// <summary>組態節點名稱。</summary>
    public const string SectionName = "Database";

    /// <summary>取得或設定連線字串。含密碼時須以環境變數 Database__ConnectionString 提供。</summary>
    public string ConnectionString { get; set; } = string.Empty;
}
