// ============================================================================
// 檔案：ISqlFileReader.cs
// 用途：讀取 .sql 檔案的介面
// 說明：規範要求 SQL 獨立存放，不寫在 C# 字串裡
// 使用：所有 Repository
// 注意：路徑必須是程式內的固定值，不可使用使用者輸入
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Database; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 讀取各 Area 的 .sql 檔案。
/// </summary>
public interface ISqlFileReader
{
    /// <summary>讀取 SQL 內容，讀過的檔案會快取。</summary>
    /// <param name="relativePath">相對於專案根目錄的路徑，例如 Areas/Upload/sql/...，須為程式內的固定值。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>SQL 內容。</returns>
    /// <exception cref="FileNotFoundException">檔案不存在時擲回。</exception>
    Task<string> ReadAsync(string relativePath, CancellationToken cancellationToken = default);
}
