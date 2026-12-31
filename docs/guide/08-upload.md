# 人員一（高睿妤）：Upload

[← 回到主目錄](README.md)

負責文件上傳、檔案儲存與案件關聯。後端改 `Areas/Upload`，前端改 `modules/documents` 中的上傳檔案。

| API | 用途 | 進度 |
| --- | --- | --- |
| `POST /api/upload/documents/post` | 多檔上傳 | 進行中：已完成筆數與總容量檢查 |
| `GET /api/upload/documents/upload-rules/query` | 取得上傳規則 | 完成 |
| `GET /api/upload/upload-batches/query` | 查詢批次上傳結果 | 待實作 |
| `GET /api/upload/documents/query` | 查詢案件關聯 | 待實作 |
| `POST /api/upload/documents/update` | 新增案件關聯 | 進行中：已完成檢核與權限檢查 |

## 功能怎麼運作

使用者按「上傳文件」後：

1. 彈窗先呼叫 `upload-rules/query` 取得限制，顯示在畫面上。
2. 選擇檔案時，前端立即檢查類型、大小與數量。
3. 填寫業務種類與流水號，按下上傳。
4. 後端重新檢查所有內容，儲存檔案並寫入資料庫。
5. 完成後關閉彈窗，主頁面重新查詢清單。

**設計重點：整批成功或整批失敗。** 五個檔案中有一個不符合時，全部都不儲存。只成功一半時，使用者很難知道要重傳哪幾個。

## 已有的檔案

| 後端檔案 | 作用 |
| --- | --- |
| `Controllers/UploadController.cs` | 五支 API 的路徑與功能編號 |
| `Services/UploadService.cs`、`Abstractions/IUploadService.cs` | 上傳規則、多檔上傳與新增案件關聯的流程 |
| `Validators/UploadDocumentsRequestValidator.cs` | 檢查整批的筆數與總容量 |
| `Validators/AddDocumentCaseRequestValidator.cs` | 檢查必填與長度 |
| `Models/` | 請求與回應的格式 |
| `Extensions/UploadServiceExtensions.cs` | 註冊 Service 與檢核器 |

| 前端檔案 | 作用 |
| --- | --- |
| `components/UploadDialog.vue` | 上傳彈窗，已完成 |
| `services/uploadService.ts` | 檢查檔案、組成表單 |
| `api/uploadApi.ts` | API 路徑 |

批次上傳結果與案件關聯目前沒有畫面，需要時再新增元件。

## 上傳限制

單批最多 5 個、單檔 10 MB、合計 10 MB，可上傳 pdf、docx、xlsx、jpg、jpeg。

限制寫在設定檔 `config/appsettings.filemanagement.json` 的 `FileRules`，不要寫死在程式裡。前端畫面會讀取同一份規則。若把總容量調大，部署用的 `nginx.conf` 也要一起調整。

## 多檔上傳的處理順序

`UploadService.UploadAsync` 已完成第 1 步，接著從第 2 步繼續：

1. 檢查整批的筆數與總容量。
2. 檢查業務種類與流水號是否填寫。
3. 每個檔案呼叫 `IFileValidator.ValidateAsync`，有任何一個不通過就整批拒絕。
4. 以 `IRequestContext.IdempotencyKey` 查詢是否已處理過，避免重複上傳。
5. 用 `IFileStorage.SaveAsync` 儲存檔案，記下每個回傳的路徑。
6. 開啟交易，寫入批次、文件、第一個版本與案件關聯。
7. 失敗時還原交易，並用 `IFileStorage.Delete` 刪除這一批已儲存的檔案。

```csharp
var savedPaths = new List<string>(); // 記錄已儲存的檔案，失敗時用來清除
try // 嘗試儲存
{
    foreach (IFormFile file in request.Files) // 逐一處理每個檔案
    {
        await using Stream stream = file.OpenReadStream(); // 開啟上傳的內容
        // 檔名使用新的識別碼，不使用原始檔名
        savedPaths.Add(await _fileStorage.SaveAsync(
            Guid.NewGuid().ToString("N"), Path.GetExtension(file.FileName), stream, cancellationToken));
    }

    // 在這裡開啟交易並寫入資料庫
}
catch // 任何一步失敗
{
    savedPaths.ForEach(_fileStorage.Delete); // 刪除這一批已儲存的檔案
    throw; // 把錯誤往外傳，由共用程式轉成統一格式
}
```

前端已處理 `Idempotency-Key`：內容相同的重試會使用同一個，內容改變才換新的。

**為什麼要手動刪除檔案？** 資料庫的交易只能還原資料庫，不會刪除磁碟上的檔案。

## 其他三支 API

### 查詢批次上傳結果

- 輸入：`batchId`。輸出建議包含上傳時間、每個檔案的名稱與結果。
- 只能查詢自己的批次，SQL 條件要包含目前登入者。
- 目前沒有畫面使用，可以最後再做。

### 查詢案件關聯

完整步驟見[範例程式與寫法](07-examples.md)，直接照做即可。

### 新增案件關聯

`AddCaseAsync` 已完成輸入檢核與文件權限檢查，還缺少：

1. 查詢同一份文件是否已有相同的業務種類與流水號，有就擲回 `AppException.Validation("案件關聯已存在")`。
2. 建立 Repository 與 `.sql`，寫入資料。
3. 移除 `AppException.NotImplemented`。

分享得到的文件不能新增案件關聯，只有擁有者與同部門可以，共用的權限檢查已經處理。

## 完成的標準

- [ ] 上傳後，清單看得到文件，版本是 v1
- [ ] 任何一個檔案不符合時，資料庫和資料夾都沒有留下資料
- [ ] 用相同的 `Idempotency-Key` 送出兩次，只會建立一次
- [ ] 至少一個成功測試、兩個失敗測試

## 開始前先決定

上傳同名檔案時，要建立另一份文件，還是自動成為新版本？經辦沒有版本管理功能，這會影響他們如何更新文件。
