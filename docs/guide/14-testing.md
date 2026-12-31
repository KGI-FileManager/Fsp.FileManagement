# 測試

[← 回到主目錄](README.md)

## 為什麼要寫測試

修改程式後執行一次測試，就能知道有沒有弄壞原本的功能，不必每次都手動操作所有畫面。

## 執行

```powershell
# 後端：在專案根目錄執行
dotnet test tests/Fsp.FileManagement.Tests

# 前端：在 Client 資料夾執行
npm run type-check
npx playwright install chromium   # 第一次才需要
npm run test
```

兩種測試都不需要資料庫，前端測試也不需要啟動後端。

## 後端測試

| 檔案 | 檢查什麼 |
| --- | --- |
| `Unit/Services/UploadServiceTests` | 上傳規則、沒有選檔案、欄位未填、沒有文件權限 |
| `Unit/Services/UserPermissionServiceTests` | 在職、帳號不存在、已離職 |
| `Unit/Services/DocumentAccessServiceTests` | 同部門、分享、再分享範圍、刪除版本、文件不存在 |
| `Unit/Validators/UploadDocumentsRequestValidatorTests` | 檔案數與總容量，包含剛好等於上限 |
| `Unit/Files/FileValidatorTests` | 副檔名、大小、假的 PDF |
| `Unit/Files/LocalFileStorageTests` | 儲存與讀取、不可覆蓋、不可存取其他資料夾 |
| `Architecture/AreaBoundaryTests` | Area 沒有互相使用、API 網址正確、每支 API 都有功能編號、沒有使用 EF 或 Dapper |
| `Architecture/SqlFileTests` | `.sql` 有開頭說明、沒有使用禁用語法 |

`Architecture` 的測試檢查架構。它失敗時，通常代表放錯位置或漏了步驟，請先看錯誤訊息，不要直接修改測試。

## 寫一個測試

每個 Service 至少寫一個成功情境、兩個失敗情境。

```csharp
[Fact(DisplayName = "沒有文件權限時，應拒絕新增案件關聯")] // 測試清單顯示的名稱
public async Task AddCaseAsync_WhenAccessIsDenied_ShouldThrowForbidden() // 方法_情境_預期結果
{
    // Arrange：準備。讓替身模擬「沒有權限」
    _documentAccessService
        .Setup(s => s.EnsureAllowedAsync(It.IsAny<string>(), It.IsAny<DocumentAction>(), It.IsAny<CancellationToken>()))
        .ThrowsAsync(AppException.Forbidden());
    UploadService service = CreateService(); // 建立要測試的對象

    // Act：執行要測試的方法，並取得擲回的錯誤
    AppException exception = await Assert.ThrowsAsync<AppException>(
        () => service.AddCaseAsync(new AddDocumentCaseRequest("doc-001", "貸款", "A001")));

    // Assert：確認結果是 403
    Assert.Equal(403, exception.StatusCode);
}
```

**替身（Mock）** 是假的物件，可以指定它要回傳什麼。這樣只測試自己的規則，不受資料庫影響。

## 前端測試

`tests/e2e/documents.spec.ts` 會開啟瀏覽器，模擬經辦與主管操作，共 13 項，包含：經辦看不到版本、上傳檢查、刪除指定版本、分享、下載，以及不同寬度沒有橫向捲軸。

修改畫面文字時，測試中尋找的文字也要一起改。

## 手動測試權限

1. 用 `staff01` 上傳文件。
2. 切換成 `staff02`，確認看不到這份文件。
3. 用 `staff01` 分享給 `90003`，只允許預覽。
4. 切換成 `staff02`，確認看得到、能預覽、不能下載。
5. 用 `staff01` 撤銷分享，再切換成 `staff02`，確認又看不到。
6. 切換成 `manager01`，確認能刪除指定版本；`staff01` 看不到「版本」。

後端完成前，可以先用 `npm run dev:mock` 走一次。
