# 人員二（林偉恩）：Edit

[← 回到主目錄](README.md)

負責版本管理：查看版本、下載歷史版本、上傳新版本與刪除指定版本。後端改 `Areas/Edit`，前端改 `modules/documents` 中的版本檔案。

版本管理只有主管可以使用，經辦看不到「版本」按鈕。

| API | 用途 | 進度 |
| --- | --- | --- |
| `POST /api/edit/documents/versions/upload` | 上傳新版本 | 待實作 |
| `GET /api/edit/documents/versions/query` | 查詢版本清單 | 待實作 |
| `GET /api/edit/documents/versions/download/history` | 下載歷史版本 | 待實作 |
| `POST /api/edit/documents/versions/delete` | 刪除**指定版本** | 待實作 |

## 功能怎麼運作

主管在清單按「版本」後，彈窗會列出所有版本，可以下載、刪除其中一個，或上傳新版本。

**設計重點：版本只增加，不修改。** 上傳新版本時新增一筆資料，舊版本保持原樣，因此隨時可以找回以前的內容。

```text
文件「申請書」  目前版本：3
├─ v1  王小明上傳
├─ v2  已刪除（資料還在，只是標記）
└─ v3  李小華上傳   ← 清單顯示、預覽與下載都使用這一版
```

## 已有的檔案

| 後端檔案 | 作用 |
| --- | --- |
| `Controllers/EditController.cs` | 四支 API 的路徑與功能編號，目前回傳 501 |
| `Models/UploadVersionRequest.cs` | 上傳新版本的請求格式 |
| `Models/DeleteVersionRequest.cs` | 刪除版本的請求格式：文件識別碼與版本號 |
| `Extensions/EditServiceExtensions.cs` | 在這裡註冊自己的 Service 與 Repository |

`Services`、`Repository`、`Abstractions` 和 `sql` 尚未建立，依[範例程式與寫法](07-examples.md)的步驟新增。

| 前端檔案 | 作用 |
| --- | --- |
| `components/VersionDialog.vue` | 版本管理彈窗，已完成 |
| `services/editService.ts` | 組成表單、整理日期 |
| `api/editApi.ts` | API 路徑 |

## 每支 API 要先檢查的權限

| 功能 | 呼叫 |
| --- | --- |
| 上傳新版本 | `EnsureAllowedAsync(id, DocumentAction.AddVersion)` |
| 查詢版本 | `EnsureAllowedAsync(id, DocumentAction.View)` |
| 下載歷史版本 | `EnsureAllowedAsync(id, DocumentAction.Download)` |
| 刪除指定版本 | `EnsureAllowedAsync(id, DocumentAction.DeleteVersion)` |

## 刪除指定版本

這支 API 必須同時使用 `DocumentId` 和 `VersionNumber`。**只用 `DocumentId` 更新會把所有版本一起刪除。**

```sql
UPDATE docfile -- 更新版本資料
SET -- 修改以下欄位
    is_deleted = 1, -- 標記為已刪除
    deleted_at = GETDATE() -- 刪除時間
FROM [FSP_FILE_MANAGEMENT].dbo.[document_file] AS docfile -- 版本資料表
WHERE docfile.document_id = @document_id -- 指定的文件
    AND docfile.version_number = @version_number -- 指定的版本，不可省略
    AND docfile.is_deleted = 0; -- 避免重複刪除
```

欄位名稱請依實際資料表調整，並補上異動人員。

- 更新筆數為 0 時，回傳 `AppException.NotFound("版本不存在或已刪除")`。
- 刪除的是目前版本時，文件的目前版本要改成剩餘版本中最大的版本號。
- 刪除最後一個版本時，文件也要標記為已刪除，並和版本放在同一個交易。
- 只標記刪除，不刪實體檔案，也不可呼叫 `IFileStorage.Delete`。

## 其他重點

- **上傳新版本：** 新版本號是「用過的最大版本號」加 1，**已刪除的版本也要算進去**，避免版本號重複。舊版本不更動。
- **檔案檢核與儲存：** 使用和人員一相同的 `IFileValidator`、`IFileStorage`。
- **同時改版：** 兩個人同時上傳可能取得相同版本號，寫入失敗時要回報「資料已被異動」，不可覆蓋。
- **版本資料格式：** `document_file` 由人員一建立第一版、人員二新增後續版本，欄位的填法要先和人員一確認。

## 每支 API 的實作步驟

### 查詢版本清單（建議第一個做）

1. 檢查 `DocumentAction.View`。
2. 查詢未刪除的版本，版本號由大到小排序。
3. 回傳前端需要的欄位：

```json
[
  { "versionNumber": 3, "originalName": "申請書.pdf", "createdByName": "李小華", "createdAt": "2026-12-28T15:20:00" }
]
```

### 下載歷史版本

1. 檢查 `DocumentAction.Download`。
2. 用文件識別碼**和**版本號查詢檔案路徑；查無資料時回傳 404。
3. 直接回傳檔案，使用 `IActionResult`，不使用 `ApiResponse`：

```csharp
// 依序為檔案內容、檔案類型、下載時的檔名
return File(_fileStorage.OpenRead(version.StoragePath), version.ContentType, version.OriginalName);
```

### 上傳新版本

1. 檢查 `DocumentAction.AddVersion`。
2. 呼叫 `IFileValidator.ValidateAsync` 檢查檔案。
3. 呼叫 `IFileStorage.SaveAsync` 儲存。
4. 開啟交易：取得新的版本號、新增版本、更新文件的目前版本。
5. 失敗時還原交易，並刪除剛才儲存的檔案。

### 刪除指定版本

1. 檢查 `DocumentAction.DeleteVersion`。
2. 開啟交易：標記指定版本。
3. 查詢剩餘的版本。有剩餘時更新目前版本；沒有剩餘時把文件也標記為已刪除。
4. 確認交易。

## 完成的標準

- [ ] 刪除 v2 後，v1 和 v3 都還在
- [ ] 刪除目前版本後，清單顯示剩餘的最大版本號
- [ ] 刪除最後一個版本後，清單看不到這份文件
- [ ] 刪除 v3 後再上傳，新版本是 v4，不是 v3
- [ ] 經辦直接用 Swagger 呼叫時得到 403
- [ ] 至少一個成功測試、兩個失敗測試
