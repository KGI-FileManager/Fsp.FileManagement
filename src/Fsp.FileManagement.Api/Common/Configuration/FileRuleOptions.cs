// ============================================================================
// 檔案：FileRuleOptions.cs
// 用途：對應設定檔 FileRules 節點：上傳限制
// 說明：前後端使用同一份規則，調整時只改設定檔
// 使用：FileValidator、UploadService、UploadDocumentsRequestValidator 與 Program.cs
// 注意：大小的單位是位元組；調整後 nginx.conf 或 IIS 的上限也要一起修改
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Configuration; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 檔案上傳規則組態。
/// </summary>
public sealed class FileRuleOptions
{
    /// <summary>組態節點名稱。</summary>
    public const string SectionName = "FileRules";

    /// <summary>取得或設定副檔名白名單（含句點）。</summary>
    public string[] AllowedExtensions { get; set; } = [];

    /// <summary>取得或設定單檔大小上限（位元組）。</summary>
    public long MaxFileSizeBytes { get; set; }

    /// <summary>取得或設定單批總容量上限（位元組）。</summary>
    public long MaxTotalSizeBytes { get; set; }

    /// <summary>取得或設定單批筆數上限。</summary>
    public int MaxFileCount { get; set; }
}
