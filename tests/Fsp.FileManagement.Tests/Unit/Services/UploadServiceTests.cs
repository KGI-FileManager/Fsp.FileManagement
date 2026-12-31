// ============================================================================
// 檔案：UploadServiceTests.cs
// 用途：測試上傳 Service：規則、欄位檢核與權限不足
// 說明：示範 Arrange（準備）、Act（執行）、Assert（確認）三段式寫法
// 使用：執行 dotnet test 時執行
// 注意：Service 的建構子新增參數時，CreateService 要一起修改
// ============================================================================

using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Areas.Upload.Services; // 上傳（人員一）的商業邏輯
using Fsp.FileManagement.Api.Areas.Upload.Validators; // 上傳（人員一）的輸入檢核
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.Extensions.Logging.Abstractions; // 測試用的空白日誌工具
using Microsoft.Extensions.Options; // 以類別讀取設定
using Moq; // 建立測試替身的套件

namespace Fsp.FileManagement.Tests.Unit.Services; // 命名空間，對應檔案所在的資料夾

public class UploadServiceTests // 上傳 Service 的測試
{
    private readonly Mock<IDocumentAccessService> _documentAccessService = new(); // 文件權限檢查的替身

    [Fact(DisplayName = "應回傳組態中的上傳規則")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void GetRules_WhenConfigured_ShouldReturnRules() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UploadService service = CreateService(); // 建立測試對象

        // Act
        UploadRulesResponse rules = service.GetRules(); // 執行要測試的方法

        // Assert
        Assert.Equal(10, rules.MaxFileCount); // 回傳的筆數上限要和設定相同
    }

    [Fact(DisplayName = "業務種類未填時，應回傳欄位錯誤")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task AddCaseAsync_WhenBusinessTypeIsEmpty_ShouldThrowValidation() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UploadService service = CreateService(); // 建立測試對象
        var request = new AddDocumentCaseRequest("doc-001", string.Empty, "A-001"); // 故意不填業務種類

        // Act
        // 執行後應該擲回 AppException，並取得內容
        AppException exception = await Assert.ThrowsAsync<AppException>(() => service.AddCaseAsync(request));

        // Assert
        Assert.True(exception.FieldErrors!.ContainsKey("businessType")); // 錯誤要指出是業務種類欄位
    }

    [Fact(DisplayName = "沒有選取檔案時，應回傳欄位錯誤")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task UploadAsync_WhenNoFiles_ShouldThrowValidation() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UploadService service = CreateService(); // 建立測試對象

        // Act
        AppException exception = await Assert.ThrowsAsync<AppException>( // 執行後應該擲回 AppException，並取得內容
            () => service.UploadAsync(new UploadDocumentsRequest())); // 送出沒有任何檔案的請求

        // Assert
        Assert.True(exception.FieldErrors!.ContainsKey("files")); // 錯誤要指出是檔案欄位
    }

    [Fact(DisplayName = "沒有文件權限時，應拒絕新增案件關聯")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task AddCaseAsync_WhenAccessIsDenied_ShouldThrowForbidden() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        _documentAccessService // 設定文件權限替身的行為
            // 指定檢查權限時的行為
            .Setup(s => s.EnsureAllowedAsync("doc-001", DocumentAction.LinkCase, It.IsAny<CancellationToken>()))
            .ThrowsAsync(AppException.Forbidden()); // 模擬沒有權限
        UploadService service = CreateService(); // 建立測試對象
        var request = new AddDocumentCaseRequest("doc-001", "貸款", "A-001"); // 內容正確的請求

        // Act
        // 執行後應該擲回 AppException，並取得內容
        AppException exception = await Assert.ThrowsAsync<AppException>(() => service.AddCaseAsync(request));

        // Assert
        Assert.Equal(403, exception.StatusCode); // 狀態碼應為 403（沒有權限）
    }

    private UploadService CreateService() // 建立測試對象，避免每個測試重複撰寫
    {
        var options = Options.Create(new FileRuleOptions // 測試用的上傳規則
        {
            AllowedExtensions = [".pdf"], // 測試時只允許 PDF
            MaxFileSizeBytes = 1024, // 單檔上限
            MaxTotalSizeBytes = 1024, // 總容量上限
            MaxFileCount = 10 // 筆數上限
        });
        return new UploadService( // 使用真正的檢核器與權限替身
            options, new AddDocumentCaseRequestValidator(), new UploadDocumentsRequestValidator(options), // 上傳規則與兩個檢核器
            _documentAccessService.Object, NullLogger<UploadService>.Instance); // 權限替身；NullLogger 不會輸出任何日誌
    }
}
