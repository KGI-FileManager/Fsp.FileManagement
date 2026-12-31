// ============================================================================
// 檔案：SqlFileReader.cs
// 用途：讀取 .sql 檔案，並把讀過的內容留在記憶體
// 說明：第一次讀取檔案，之後直接使用暫存內容
// 使用：所有 Repository 透過 ISqlFileReader 使用
// 注意：執行中修改 .sql 不會生效，要重新啟動後端
// ============================================================================

using System.Collections.Concurrent; // 可同時存取的集合

namespace Fsp.FileManagement.Api.Common.Database; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// <see cref="ISqlFileReader"/> 的預設實作。
/// </summary>
public sealed class SqlFileReader : ISqlFileReader
{
    private readonly ConcurrentDictionary<string, string> _cache = new(); // 暫存讀過的 SQL；可以安全地被多個請求同時使用

    /// <inheritdoc />
    public async Task<string> ReadAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(relativePath, out string? cached)) // 這個檔案已經讀過
        {
            return cached; // 直接回傳暫存內容，不再讀取檔案
        }

        string fullPath = Path.Combine(AppContext.BaseDirectory, relativePath); // 組出 .sql 檔案的完整路徑
        string content = await File.ReadAllTextAsync(fullPath, cancellationToken); // 讀取檔案內容
        return _cache.GetOrAdd(relativePath, content); // 存入暫存後回傳
    }
}
