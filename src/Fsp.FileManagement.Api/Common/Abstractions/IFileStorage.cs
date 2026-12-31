// ============================================================================
// 檔案：IFileStorage.cs
// 用途：實體檔案的存取介面：儲存、開啟、刪除
// 說明：各組員不直接操作磁碟，之後改用其他儲存方式時不必修改功能程式
// 使用：人員一、人員二與人員三的 Service
// 注意：軟刪除不可呼叫 Delete，只有上傳失敗要清除時才使用
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 實體檔案存取。各 Area 不可自行使用 File 類別或組合實體路徑。
/// </summary>
public interface IFileStorage
{
    /// <summary>儲存檔案，不覆蓋既有檔案。</summary>
    /// <param name="fileKey">檔案唯一識別碼，僅允許英數字、連字號與底線。</param>
    /// <param name="extension">副檔名（含句點）。</param>
    /// <param name="content">檔案內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>相對路徑，寫入資料庫的 storage_path。</returns>
    Task<string> SaveAsync(
        // 識別碼、副檔名、檔案內容與取消標記
        string fileKey, string extension, Stream content, CancellationToken cancellationToken = default);

    /// <summary>開啟檔案讀取串流，由呼叫端負責釋放。</summary>
    /// <param name="storagePath">相對路徑。</param>
    /// <returns>讀取串流。</returns>
    Stream OpenRead(string storagePath);

    /// <summary>刪除檔案。只用於上傳失敗的補償清除，軟刪除不可呼叫。</summary>
    /// <param name="storagePath">相對路徑。</param>
    void Delete(string storagePath);
}
