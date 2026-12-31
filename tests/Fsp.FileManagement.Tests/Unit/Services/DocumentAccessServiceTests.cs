// ============================================================================
// 檔案：DocumentAccessServiceTests.cs
// 用途：測試文件權限規則，涵蓋同部門、分享、再分享、刪除與文件不存在
// 說明：資料庫與登入者都使用替身，因此不需要真正的資料庫
// 使用：執行 dotnet test 時執行
// 注意：修改權限規則前先修改測試，可以確認影響範圍
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Fsp.FileManagement.Api.Common.Services; // 後端共用的商業邏輯
using Microsoft.Extensions.Logging.Abstractions; // 測試用的空白日誌工具
using Moq; // 建立測試替身的套件

namespace Fsp.FileManagement.Tests.Unit.Services; // 命名空間，對應檔案所在的資料夾

public class DocumentAccessServiceTests // 文件權限規則的測試
{
    private const string DocumentId = "doc-001"; // 測試用的文件識別碼
    private static readonly string[] _groupNumbers = ["90001"]; // 測試使用者所屬的群組

    [Fact(DisplayName = "同部門人員應可查看文件")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task EnsureAllowedAsync_WhenSameDepartment_ShouldAllow() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        DocumentAccessService service = CreateService(new DocumentAccessFacts("other", "DEPT_A", [])); // 同部門其他人的文件

        // Act
        Exception? exception = await Record.ExceptionAsync( // 執行操作並記錄是否擲回例外
            () => service.EnsureAllowedAsync(DocumentId, DocumentAction.View)); // 執行要測試的操作：查看

        // Assert
        Assert.Null(exception); // 沒有擲回例外，代表允許
    }

    [Theory(DisplayName = "他部門人員只能執行分享授予的操作")] // 同一個測試使用多組資料，每組各執行一次
    [InlineData(DocumentAction.View, true)] // 可以查看
    [InlineData(DocumentAction.Preview, true)] // 分享允許預覽
    [InlineData(DocumentAction.Download, false)] // 分享沒有允許下載
    [InlineData(DocumentAction.AddVersion, false)] // 他部門不能改版
    [InlineData(DocumentAction.Share, true)] // 可以再分享
    // 測試方法，命名為「方法_情境_預期結果」
    public async Task EnsureAllowedAsync_WhenSharedPreviewOnly_ShouldFollowGrantedActions(
        DocumentAction action, bool isAllowed) // 操作種類與是否應該允許
    {
        // Arrange
        DocumentAccessService service = CreateService( // 建立測試對象，並指定文件資料
            // 他部門的文件，收到只能預覽、不限期的分享
            new DocumentAccessFacts("other", "DEPT_B", [new EffectiveShare(true, false, null)]));

        // Act
        // 執行操作並記錄是否擲回例外
        Exception? exception = await Record.ExceptionAsync(() => service.EnsureAllowedAsync(DocumentId, action));

        // Assert
        Assert.Equal(isAllowed, exception is null); // 允許時不會擲回例外
    }

    [Fact(DisplayName = "他部門且沒有分享時應拒絕")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task EnsureAllowedAsync_WhenNotShared_ShouldThrowForbidden() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        // 他部門的文件，而且沒有分享
        DocumentAccessService service = CreateService(new DocumentAccessFacts("other", "DEPT_B", []));

        // Act
        AppException exception = await Assert.ThrowsAsync<AppException>( // 執行後應該擲回 AppException，並取得內容
            () => service.EnsureAllowedAsync(DocumentId, DocumentAction.View)); // 執行要測試的操作：查看

        // Assert
        Assert.Equal(403, exception.StatusCode); // 狀態碼應為 403（沒有權限）
    }

    [Theory(DisplayName = "再分享不可超過自己取得的權限與期限")] // 同一個測試使用多組資料，每組各執行一次
    [InlineData(true, false, 5, true)] // 期限比自己短：允許
    [InlineData(true, false, 10, true)] // 期限和自己相同：允許
    [InlineData(true, false, 11, false)] // 期限比自己長：拒絕
    [InlineData(true, false, null, false)] // 不限期：拒絕
    [InlineData(true, true, 5, false)] // 授予自己沒有的下載權限：拒絕
    public async Task EnsureCanShareAsync_WhenResharing_ShouldLimitToOwnShare( // 測試方法，命名為「方法_情境_預期結果」
        bool canPreview, bool canDownload, int? expiresInDays, bool isAllowed) // 要授予的權限、天數與是否應該允許
    {
        // Arrange：自己取得的分享只能預覽，10 天後到期。
        DateTime today = new(2026, 12, 29);
        DocumentAccessService service = CreateService( // 建立測試對象，並指定文件資料
            // 自己收到的分享：只能預覽，10 天後到期
            new DocumentAccessFacts("other", "DEPT_B", [new EffectiveShare(true, false, today.AddDays(10))]));
        // 把天數轉成日期；null 代表不限期
        DateTime? expiresAt = expiresInDays is null ? null : today.AddDays(expiresInDays.Value);

        // Act
        Exception? exception = await Record.ExceptionAsync(() => service.EnsureCanShareAsync( // 執行操作並記錄是否擲回例外
            DocumentId, new EffectiveShare(canPreview, canDownload, expiresAt))); // 要授予的分享內容

        // Assert
        Assert.Equal(isAllowed, exception is null); // 允許時不會擲回例外
    }

    [Theory(DisplayName = "刪除版本須具備主管的刪除功能")] // 同一個測試使用多組資料，每組各執行一次
    [InlineData(true)] // 有刪除功能：允許
    [InlineData(false)] // 沒有刪除功能：拒絕
    // 測試方法，命名為「方法_情境_預期結果」
    public async Task EnsureAllowedAsync_WhenDeleting_ShouldRequireDeleteFunction(bool hasDeleteFunction)
    {
        // Arrange
        DocumentAccessService service = CreateService( // 建立測試對象，並指定文件資料
            new DocumentAccessFacts("staff01", "DEPT_A", []), hasDeleteFunction); // 自己的文件，並指定有沒有刪除功能

        // Act
        Exception? exception = await Record.ExceptionAsync( // 執行操作並記錄是否擲回例外
            () => service.EnsureAllowedAsync(DocumentId, DocumentAction.DeleteVersion)); // 執行要測試的操作：刪除

        // Assert
        Assert.Equal(hasDeleteFunction, exception is null); // 有刪除功能時不會擲回例外
    }

    [Fact(DisplayName = "文件不存在或已刪除時應回傳查無資料")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task EnsureAllowedAsync_WhenDocumentMissing_ShouldThrowNotFound() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        DocumentAccessService service = CreateService(null); // 模擬查不到文件

        // Act
        AppException exception = await Assert.ThrowsAsync<AppException>( // 執行後應該擲回 AppException，並取得內容
            () => service.EnsureAllowedAsync(DocumentId, DocumentAction.View)); // 執行要測試的操作：查看

        // Assert
        Assert.Equal(404, exception.StatusCode); // 狀態碼應為 404（查無資料）
    }

    // 建立測試對象；資料庫與登入者都使用替身
    private static DocumentAccessService CreateService(DocumentAccessFacts? facts, bool hasDeleteFunction = false)
    {
        var repository = new Mock<IDocumentAccessRepository>(); // 資料庫的替身，不會真的連線
        // 指定查詢時回傳的文件資料
        repository.Setup(r => r.FindAsync(DocumentId, _groupNumbers, It.IsAny<CancellationToken>())).ReturnsAsync(facts);

        var currentUser = new Mock<ICurrentUser>(); // 登入者的替身
        currentUser.SetupGet(u => u.UserId).Returns("staff01"); // 登入者是 staff01
        currentUser.SetupGet(u => u.DepartmentId).Returns("DEPT_A"); // 登入者屬於甲部
        currentUser.SetupGet(u => u.GroupNumbers).Returns(_groupNumbers); // 登入者所屬的群組
        currentUser.Setup(u => u.HasFunction(FunctionIds.DeleteVersion)).Returns(hasDeleteFunction); // 指定有沒有刪除功能

        return new DocumentAccessService( // 使用替身建立真正要測試的 Service
            repository.Object, currentUser.Object, NullLogger<DocumentAccessService>.Instance); // NullLogger 不會輸出任何日誌
    }
}
