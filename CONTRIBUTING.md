# 開發流程

## 分支

`main` 隨時可執行，不直接推送。每個功能開一條短分支，合併後刪除，不使用每人一條的長期分支。

| 人員 | 分支範例 |
| :--- | :--- |
| 人員一 | `feature/upload-documents` |
| 人員二 | `feature/edit-version-upload` |
| 人員三 | `feature/share-search` |
| 人員四 | `feature/permission-grants` |
| 共用調整 | `common/response-format` |

```powershell
# 開始
git switch main
git pull
git switch -c feature/upload-documents

# 開發中
git add .
git commit -m "feat(upload): 新增多檔上傳"

# 送出前先同步 main
git fetch origin
git merge origin/main
git push -u origin feature/upload-documents
```

到 GitHub 建立 Pull Request，CI 通過且一人核准後，以 **Squash and merge** 合併。

建議一條分支只做一至兩支 API，兩三天內合併。

## 完成一支 API

以 `sd-api-401`（`Api/Areas/Permission` 的 `/api/me`）為範本：

1. `sql/[api編號]_[用途]/`：建立 `.sql`，加上開頭註解。
2. `Models/`：Request、Response。
3. `Validators/`：輸入檢核，範例為 `AddDocumentCaseRequestValidator` 與 `UploadDocumentsRequestValidator`。
4. `Abstractions/` 與 `Repository/`：只負責讀寫資料。
5. `Services/`：商業邏輯；存取文件前先呼叫 `IDocumentAccessService`。
6. `Extensions/`：註冊 Service 與 Repository。
7. `Controllers/`：將 501 換成呼叫 Service；新的 API 須加上 `[RequireFunction]`，做法見 [docs/guide/12-permission-design.md](docs/guide/12-permission-design.md)。
8. 補測試，並更新 README 的 API 狀態。

交易由 Service 以 C# 控制，SQL 檔內不寫 `BEGIN TRANSACTION`。

## 完成一個畫面功能

資料流固定為 `元件 → service → api → client.ts`，以 `Client/src/modules/documents` 的上傳為範本，步驟見 [docs/guide/07-examples.md](docs/guide/07-examples.md)。

## 誰可以改哪裡

- 不可用群組名稱判斷權限，一律使用功能編號。
- `Api/Areas/<自己>`，以及 `Client/src/modules/documents` 內自己的元件、api 與 service：自行決定。
- `DocumentsPage.vue`、`DocumentTable.vue` 與 `types.ts` 為共用檔案：修改前先告知人員三。
- `Api/Common`、`Api/Program.cs`，以及 `Client/src` 下 `modules` 以外的資料夾：另開 `common/` 分支，先通知全組。
- 只有一個 Area 使用的東西留在該 Area，兩個以上才移到共用。
