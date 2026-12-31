// ============================================================================
// 檔案：FileStorageOptions.cs
// 用途：對應設定檔 FileStorage 節點：檔案儲存位置
// 說明：可以是本機資料夾，也可以是檔案伺服器的共用路徑
// 使用：LocalFileStorage
// 注意：不可放在 wwwroot，否則任何人都能直接下載
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Configuration; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 檔案儲存組態。
/// </summary>
public sealed class FileStorageOptions
{
    /// <summary>組態節點名稱。</summary>
    public const string SectionName = "FileStorage";

    /// <summary>取得或設定儲存根目錄，可為本機資料夾或 UNC 路徑，不可位於 wwwroot 下。</summary>
    public string RootPath { get; set; } = string.Empty;
}
