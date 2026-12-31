// ============================================================================
// 檔案：UserPermissionServiceTests.cs
// 用途：測試使用者權限：在職、不存在與已離職
// 說明：使用替身模擬資料庫的查詢結果
// 使用：執行 dotnet test 時執行
// 注意：更換權限來源時，新的實作也要有相同情境的測試
// ============================================================================

using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 權限（人員四）的介面
using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式
using Fsp.FileManagement.Api.Areas.Permission.Services; // 權限（人員四）的商業邏輯
using Microsoft.Extensions.Logging.Abstractions; // 測試用的空白日誌工具
using Moq; // 建立測試替身的套件

namespace Fsp.FileManagement.Tests.Unit.Services; // 命名空間，對應檔案所在的資料夾

public class UserPermissionServiceTests // 使用者權限 Service 的測試
{
    private const string UserId = "staff01"; // 測試用的員工代號

    [Fact(DisplayName = "在職員工應可取得群組授予的功能")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task GetAsync_WhenUserIsActive_ShouldReturnFunctions() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UserPermissionService service = CreateService(CreateProfile(isResigned: false)); // 模擬在職員工

        // Act
        UserPermission actual = await service.GetAsync(UserId); // 執行要測試的方法

        // Assert
        Assert.Equal(FunctionIds.UploadDocuments, Assert.Single(actual.FunctionIds)); // 應該只有一個功能，而且是多檔上傳
    }

    [Fact(DisplayName = "帳號不存在時應拒絕")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task GetAsync_WhenUserDoesNotExist_ShouldThrowForbidden() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UserPermissionService service = CreateService(null); // 模擬帳號不存在

        // Act
        // 執行後應該擲回 AppException，並取得內容
        AppException exception = await Assert.ThrowsAsync<AppException>(() => service.GetAsync(UserId));

        // Assert
        Assert.Equal(403, exception.StatusCode); // 狀態碼應為 403（沒有權限）
    }

    [Fact(DisplayName = "已離職員工應拒絕")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public async Task GetAsync_WhenUserIsResigned_ShouldThrowForbidden() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        UserPermissionService service = CreateService(CreateProfile(isResigned: true)); // 模擬已離職員工

        // Act
        // 執行後應該擲回 AppException，並取得內容
        AppException exception = await Assert.ThrowsAsync<AppException>(() => service.GetAsync(UserId));

        // Assert
        Assert.Equal(403, exception.StatusCode); // 狀態碼應為 403（沒有權限）
    }

    private static UserPermissionService CreateService(UserProfile? profile) // 建立測試對象，並指定查到的使用者
    {
        var repository = new Mock<IUserProfileRepository>(); // 使用者資料存取的替身
        repository.Setup(r => r.FindAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(profile); // 指定查詢時回傳的使用者
        // 使用替身建立真正要測試的 Service
        return new UserPermissionService(repository.Object, NullLogger<UserPermissionService>.Instance);
    }

    private static UserProfile CreateProfile(bool isResigned) // 建立測試用的使用者
    {
        return new UserProfile(UserId, "測試經辦", "DEPT_A", "測試甲部", isResigned, // 依序為代號、姓名、部門與是否離職
            [new UserGroup("90001", "測試甲部－經辦", "DEPT_A")], [FunctionIds.UploadDocuments]); // 所屬群組，以及可用的功能
    }
}
