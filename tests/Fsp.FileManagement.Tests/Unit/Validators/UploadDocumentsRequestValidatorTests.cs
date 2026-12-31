// ============================================================================
// 檔案：UploadDocumentsRequestValidatorTests.cs
// 用途：測試整批上傳的檔案數與總容量
// 說明：特別測試「剛好等於上限」，因為大於與大於等於最容易寫錯
// 使用：執行 dotnet test 時執行
// 注意：上限改變時不需要修改，因為測試使用自己的設定
// ============================================================================

using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Areas.Upload.Validators; // 上傳（人員一）的輸入檢核
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Microsoft.AspNetCore.Http; // HTTP 請求與回應
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Tests.Unit.Validators; // 命名空間，對應檔案所在的資料夾

public class UploadDocumentsRequestValidatorTests // 整批上傳檢核的測試
{
    [Theory(DisplayName = "應檢核單批筆數與總容量，剛好等於上限時可通過")] // 同一個測試使用多組資料，每組各執行一次
    [InlineData(1, 100, true)] // 一個小檔案：通過
    [InlineData(5, 200, true)] // 剛好等於筆數與總容量上限：通過
    [InlineData(0, 0, false)] // 沒有檔案：不通過
    [InlineData(6, 1, false)] // 超過筆數：不通過
    [InlineData(2, 501, false)] // 超過總容量：不通過
    // 測試方法，命名為「方法_情境_預期結果」
    public void Validate_WithVariousBatches_ShouldReturnExpectedResult(int fileCount, long fileSize, bool isValid)
    {
        // Arrange
        var validator = new UploadDocumentsRequestValidator(Options.Create(new FileRuleOptions // 建立測試對象，並指定規則
        {
            AllowedExtensions = [".pdf"], // 測試時只允許 PDF
            MaxFileSizeBytes = 1000, // 單檔上限；這個測試不檢查單檔
            MaxTotalSizeBytes = 1000, // 總容量上限
            MaxFileCount = 5 // 筆數上限
        }));
        var request = new UploadDocumentsRequest // 建立測試用的請求
        {
            Files = Enumerable.Range(1, fileCount) // 產生指定數量的檔案
                // 只需要檔案大小，因此內容使用空的串流
                .Select(index => (IFormFile)new FormFile(Stream.Null, 0, fileSize, "files", $"file{index}.pdf"))
                .ToList() // 轉成清單
        };

        // Act
        bool actual = validator.Validate(request).IsValid; // 執行檢核

        // Assert
        Assert.Equal(isValid, actual); // 檢核結果要符合預期
    }
}
