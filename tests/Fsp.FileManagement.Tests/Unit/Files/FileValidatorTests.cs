// ============================================================================
// 檔案：FileValidatorTests.cs
// 用途：測試單一檔案的檢核規則
// 說明：使用多組檔名與內容，確認應該通過與不通過的情況
// 使用：執行 dotnet test 時執行
// 注意：允許新的檔案類型時，要新增對應的測試資料
// ============================================================================

using System.Text; // 文字編碼
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Files; // 後端共用的檔案工具
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Tests.Unit.Files; // 命名空間，對應檔案所在的資料夾

public class FileValidatorTests // 單檔檢核的測試
{
    [Theory(DisplayName = "應同時檢核副檔名、大小與實際內容")] // 同一個測試使用多組資料，每組各執行一次
    [InlineData("contract.pdf", "%PDF-1.7", true)] // 正常的 PDF：通過
    [InlineData("contract.PDF", "%PDF-1.7", true)] // 副檔名大寫：通過
    [InlineData("virus.exe", "%PDF-1.7", false)] // 不允許的副檔名：不通過
    [InlineData("fake.pdf", "not a pdf", false)] // 內容不是 PDF：不通過
    [InlineData("empty.pdf", "", false)] // 空檔案：不通過
    [InlineData("large.pdf", "%PDF-1.7 too large content", false)] // 超過 20 位元組：不通過
    public async Task ValidateAsync_WithVariousFiles_ShouldReturnExpectedResult( // 測試方法，命名為「方法_情境_預期結果」
        string fileName, string content, bool isValid) // 檔名、檔案內容與是否應該通過
    {
        // Arrange
        var validator = new FileValidator(Options.Create(new FileRuleOptions // 建立測試對象，並指定規則
        {
            AllowedExtensions = [".pdf"], // 測試時只允許 PDF
            MaxFileSizeBytes = 20, // 上限設得很小，方便測試
            MaxFileCount = 1 // 這個測試不會用到，但設定需要完整
        }));
        using var stream = new MemoryStream(Encoding.ASCII.GetBytes(content)); // 把文字轉成檔案內容

        // Act
        string? error = await validator.ValidateAsync(fileName, stream); // 執行檢核並取得錯誤訊息

        // Assert
        Assert.Equal(isValid, error is null); // 通過時錯誤訊息為 null
    }
}
