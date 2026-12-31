// ============================================================================
// 檔案：LocalFileStorageTests.cs
// 用途：測試檔案儲存、讀取與路徑安全
// 說明：在電腦的暫存資料夾實際讀寫，測試結束後自動刪除
// 使用：執行 dotnet test 時執行
// 注意：不會碰到專案的 App_Data
// ============================================================================

using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Files; // 後端共用的檔案工具
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Tests.Unit.Files; // 命名空間，對應檔案所在的資料夾

public sealed class LocalFileStorageTests : IDisposable // 檔案儲存的測試；IDisposable 讓測試結束後自動清理
{
    // 測試專用的暫存資料夾；每次名稱都不同，不會互相影響
    private readonly string _rootPath = Path.Combine(Path.GetTempPath(), $"fsp-{Guid.NewGuid():N}");

    public void Dispose() // 每個測試結束後執行
    {
        if (Directory.Exists(_rootPath)) // 暫存資料夾存在
        {
            Directory.Delete(_rootPath, recursive: true); // 連同裡面的檔案一起刪除
        }
    }

    [Fact(DisplayName = "儲存後應可讀回相同內容")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task SaveAsync_WithValidFile_ShouldBeReadable() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        LocalFileStorage storage = CreateStorage(); // 建立測試對象
        byte[] expected = [1, 2, 3]; // 預期讀回的內容

        // Act
        string storagePath = await storage.SaveAsync("file-001", ".PDF", new MemoryStream(expected)); // 儲存檔案，並取得相對路徑

        // Assert
        await using Stream stream = storage.OpenRead(storagePath); // 開啟剛才儲存的檔案
        using var actual = new MemoryStream(); // 存放讀回的內容
        await stream.CopyToAsync(actual); // 把讀到的內容放進記憶體
        Assert.Equal(expected, actual.ToArray()); // 讀回的內容要和存入時相同
    }

    [Fact(DisplayName = "識別碼重複時不得覆蓋既有檔案")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task SaveAsync_WhenFileExists_ShouldThrow() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        LocalFileStorage storage = CreateStorage(); // 建立測試對象
        await storage.SaveAsync("file-001", ".pdf", new MemoryStream([1])); // 先儲存第一個檔案

        // Act
        Task ActAsync() => storage.SaveAsync("file-001", ".pdf", new MemoryStream([2])); // 以相同的識別碼再存一次

        // Assert
        await Assert.ThrowsAsync<IOException>(ActAsync); // 應該擲回檔案錯誤，而不是覆蓋
    }

    [Fact(DisplayName = "路徑超出根目錄時應拒絕")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void OpenRead_WhenPathEscapesRoot_ShouldThrow() // 測試方法，命名為「方法_情境_預期結果」
    {
        // 嘗試讀取根目錄外的檔案，應該擲回例外
        Assert.Throws<InvalidOperationException>(() => CreateStorage().OpenRead("../secret.txt"));
    }

    private LocalFileStorage CreateStorage() // 建立測試對象，避免每個測試重複撰寫
    {
        return new LocalFileStorage(Options.Create(new FileStorageOptions { RootPath = _rootPath })); // 使用測試專用的資料夾
    }
}
