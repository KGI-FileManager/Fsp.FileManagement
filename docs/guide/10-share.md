# 人員三（林育廷）：Share

[← 回到主目錄](README.md)

負責查詢、預覽、下載與分享。後端改 `Areas/Share`，前端負責文件管理中心的主頁面與相關元件。

| API | 用途 | 進度 |
| --- | --- | --- |
| `GET /api/share/documents` | 查詢文件清單 | 待實作 |
| `GET /api/share/documents/preview` | 預覽 | 待實作 |
| `GET /api/share/documents/download` | 下載 | 待實作 |
| `POST /api/share/documents/shares/settings` | 分享給群組 | 待實作 |
| `GET /api/share/documents/shares/history` | 查詢分享紀錄 | 待實作 |
| `POST /api/share/delete` | 撤銷分享 | 待實作 |

## 功能怎麼運作

清單是整個系統的入口，其他三個人的功能都從這裡開啟。

**設計重點：在 SQL 就排除沒有權限的文件。** 不可以先查出全部，再用程式過濾，否則總筆數和分頁都會錯誤，也可能洩漏其他部門有多少文件。

**分享給群組而不是個人。** 人員異動時，只要調整群組成員，不必逐份文件重新分享。

## 已有的檔案

| 後端檔案 | 作用 |
| --- | --- |
| `Controllers/ShareController.cs` | 六支 API 的路徑與功能編號，目前回傳 501 |
| `Models/SearchDocumentsRequest.cs` | 查詢條件與分頁 |
| `Models/CreateShareRequest.cs`、`RevokeShareRequest.cs` | 建立與撤銷分享的請求格式 |
| `Extensions/ShareServiceExtensions.cs` | 在這裡註冊自己的 Service 與 Repository |

| 前端檔案 | 作用 |
| --- | --- |
| `pages/DocumentsPage.vue` | 主頁面，已完成；其他人要加功能時會改到，由您協調 |
| `components/DocumentSearchFilter.vue`、`DocumentTable.vue` | 查詢條件與清單，已完成 |
| `components/PreviewDialog.vue`、`ShareDialog.vue` | 預覽與分享彈窗，已完成 |
| `services/shareService.ts`、`api/shareApi.ts` | 整理查詢條件、API 路徑 |

## 查詢清單的回應格式

前端預期的格式寫在 `types.ts` 的 `DocumentPage`，目前是暫定。後端完成後欄位名稱要一致：

```json
{
  "items": [
    {
      "documentId": "...", "name": "申請書.pdf", "businessType": "股票掛失", "businessNumber": "A-001",
      "currentVersion": 2, "departmentName": "甲部", "createdByName": "王小明", "createdAt": "2026-12-28T15:20:00"
    }
  ],
  "totalCount": 1
}
```

## 每支 API 要先檢查的權限

| 功能 | 呼叫 |
| --- | --- |
| 查詢清單 | `GetScope()`，把結果當作 SQL 條件 |
| 預覽 | `EnsureAllowedAsync(id, DocumentAction.Preview)` |
| 下載 | `EnsureAllowedAsync(id, DocumentAction.Download)` |
| 建立或再分享 | `EnsureCanShareAsync(id, 要授予的內容)` |
| 查詢分享紀錄 | `EnsureAllowedAsync(id, DocumentAction.Share)` |

## 清單的權限條件

清單必須和單一文件的檢查使用相同規則：自己擁有、同部門，或有效分享給自己的群組。

```sql
WHERE doc.is_deleted = 0 -- 排除已刪除的文件
    AND
    (
        doc.owner_id = @user_id -- 自己上傳的
        OR doc.department_id = @department_id -- 或自己部門的
        OR EXISTS -- 或有效分享給自己群組的
        (
            SELECT 1 -- 只需要知道是否存在
            FROM [FSP_FILE_MANAGEMENT].dbo.[document_share] AS share -- 分享紀錄
            WHERE share.document_id = doc.row_sequence -- 同一份文件
                -- 分享對象是自己的群組
                AND CHARINDEX(N',' + share.recipient_id + N',', N',' + @group_numbers + N',') > 0
                AND share.is_deleted = 0 -- 沒有撤銷
                AND (share.expires_at IS NULL OR share.expires_at > GETDATE()) -- 沒有到期
        )
    )
```

`@group_numbers` 是以逗號連接的群組編號：

```csharp
DocumentAccessScope scope = _documentAccessService.GetScope(); // 取得可見範圍
// 把群組編號以逗號連接，例如 90001,90005
command.Parameters.Add("@group_numbers", SqlDbType.NVarChar, -1).Value = string.Join(',', scope.GroupNumbers);
```

## 建立分享

```csharp
// 要授予的權限與期限超過自己的範圍時，擲回 403
await _documentAccessService.EnsureCanShareAsync(
    request.DocumentId,
    new EffectiveShare(request.CanPreview, request.CanDownload, request.ExpiresAt),
    cancellationToken);
```

- **分享對象是群組：** `document_share.recipient_id` 存放群組編號。
- **可以再分享：** 給出去的權限和期限不可超過自己取得的範圍，上面的方法會檢查。
- **避免重複：** 新增前先查同一文件、同一群組是否已有未撤銷的紀錄，有就更新。
- **更新既有分享：** 不可讓後來的人把原本較大的權限改小。
- **撤銷：** 更新 `is_deleted` 與 `deleted_at`，不刪除資料。撤銷前要確認操作者有權處理這筆分享。

## 預覽與下載

兩支 API 都直接回傳檔案，不使用 `ApiResponse`，並且要設定正確的 `Content-Type`。前端依它判斷能不能預覽，只有 PDF、JPG 與 PNG 會直接顯示。

```csharp
return File(_fileStorage.OpenRead(file.StoragePath), file.ContentType); // 直接回傳檔案內容與類型
```

## 實作順序與步驟

### 1. 查詢文件清單（最優先，其他功能都需要它）

1. 呼叫 `GetScope()` 取得可見範圍。
2. 限制 `PageSize` 的最大值，例如 100。
3. 用同樣的條件查詢總筆數與這一頁的資料。
4. 分頁使用 `OFFSET … FETCH NEXT`，並固定排序，例如建立時間由新到舊、再依識別碼。沒有固定排序時，換頁可能出現重複資料。
5. 沒有填寫的條件不要限制，例如 `(@name IS NULL OR doc.name LIKE …)`，欄位名稱依實際資料表調整。

### 2. 預覽與下載

1. 檢查 `DocumentAction.Preview` 或 `Download`。
2. 查詢目前版本的檔案路徑與類型。
3. 用 `IFileStorage.OpenRead` 回傳。

### 3. 建立分享

1. 檢查到期時間不可早於現在；預覽和下載至少要選一項。
2. 呼叫 `EnsureCanShareAsync`。
3. 同一份文件、同一個群組已有未撤銷的紀錄時更新，沒有才新增。

### 4. 分享紀錄與撤銷

1. 分享紀錄檢查 `DocumentAction.Share`。
2. 撤銷時先用 `ShareId` 找到文件，再檢查權限，最後把 `is_deleted` 改為 1。

## 分享的例子

甲部把文件分享給「乙部－經辦」，只允許預覽，12 月 31 日到期。

| 乙部經辦想做的事 | 結果 | 原因 |
| --- | --- | --- |
| 預覽 | 可以 | 分享允許預覽 |
| 下載 | 不可以 | 分享沒有允許下載 |
| 再分享給丙部，允許預覽，12 月 20 日到期 | 可以 | 沒有超過自己的權限與期限 |
| 再分享給丙部，允許下載 | 不可以 | 自己也沒有下載權限 |
| 再分享給丙部，不限期 | 不可以 | 超過自己的期限 |
| 上傳新版本 | 不可以 | 分享不包含改版 |

## 完成的標準

- [ ] 乙部看不到甲部沒有分享的文件，總筆數也不包含它
- [ ] 分享、到期、撤銷後，清單和單一文件的結果一致
- [ ] 上表的六種情況都符合
- [ ] 至少一個成功測試、兩個失敗測試

## 尚待確認

目前沒有 API 能提供群組清單，因此分享時由使用者輸入群組編號。

撤銷分享時，再分享出去的紀錄是否一起失效，也還沒有決定。若要一起失效，資料表需要記錄「由哪一筆分享產生」。
