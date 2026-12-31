// ============================================================================
// 檔案：LocalFileStorage.cs
// 用途：把檔案儲存到本機資料夾或檔案伺服器
// 說明：檔名使用識別碼，並依月份分資料夾；不使用原始檔名，避免重複或不安全的字元
// 使用：各 Area 透過 IFileStorage 使用
// 注意：Resolve 方法負責防止存取根目錄以外的檔案，不可移除
// ============================================================================

using System.Text.RegularExpressions; // 正規表示式：檢查文字格式
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Common.Files; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 將檔案存於本機資料夾或檔案伺服器共用路徑。
/// </summary>
public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath; // 檔案儲存的根目錄

    /// <summary>初始化 <see cref="LocalFileStorage"/> 的新執行個體。</summary>
    /// <param name="options">檔案儲存組態。</param>
    public LocalFileStorage(IOptions<FileStorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        _rootPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.Value.RootPath)); // 轉成完整路徑，並去掉結尾的斜線
    }

    /// <inheritdoc />
    public async Task<string> SaveAsync(
        // 識別碼、副檔名、檔案內容與取消標記
        string fileKey, string extension, Stream content, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content); // 沒有提供檔案內容時立即報錯
        // 只允許英數字等安全字元，避免組出危險的路徑
        if (!Regex.IsMatch(fileKey, @"\A[A-Za-z0-9_-]+\z") || !Regex.IsMatch(extension, @"\A\.[A-Za-z0-9]+\z"))
        {
            throw new ArgumentException("檔案識別碼或副檔名格式不正確。"); // 格式錯誤代表程式呼叫方式有問題
        }

        // 依月份分資料夾，避免單一資料夾檔案過多。
        string relativePath = $"{DateTime.Now:yyyyMM}/{fileKey}{extension.ToLowerInvariant()}";
        string fullPath = Resolve(relativePath); // 轉成完整路徑，並確認沒有超出根目錄
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!); // 資料夾不存在時自動建立

        // CreateNew：檔名已存在時直接失敗，不覆蓋既有檔案。
        var target = new FileStream(
            // 81920 是緩衝區大小；None 代表寫入時不讓其他程式開啟
            fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        try // 嘗試執行，失敗時跳到 catch
        {
            await content.CopyToAsync(target, cancellationToken); // 把檔案內容寫入磁碟
            await target.DisposeAsync(); // 關閉檔案，確保內容全部寫入
        }
        catch // 任何錯誤都會進入這裡
        {
            // 寫入中斷或取消時不留下殘檔。
            await target.DisposeAsync();
            File.Delete(fullPath); // 刪除寫到一半的檔案
            throw; // 把原本的錯誤往外傳
        }

        return relativePath; // 只回傳相對路徑，之後更換根目錄也不影響資料庫
    }

    /// <inheritdoc />
    public Stream OpenRead(string storagePath)
    {
        return new FileStream( // 開啟檔案
            // 唯讀開啟，並允許其他人同時讀取
            Resolve(storagePath), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
    }

    /// <inheritdoc />
    public void Delete(string storagePath)
    {
        File.Delete(Resolve(storagePath)); // 確認路徑安全後刪除
    }

    private string Resolve(string relativePath) // 把相對路徑轉成完整路徑，並防止存取根目錄以外的檔案
    {
        string fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath)); // 組合路徑，並解析 ../ 等相對符號
        // 結果不在根目錄底下
        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("檔案路徑超出儲存根目錄。"); // 拒絕存取
        }

        return fullPath; // 路徑安全，可以使用
    }
}
