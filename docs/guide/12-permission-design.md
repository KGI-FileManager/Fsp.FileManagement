# 權限設計

[← 回到主目錄](README.md)

## 兩種權限要分清楚

| | 功能權限 | 文件權限 |
| :--- | :--- | :--- |
| 回答的問題 | 這個人能不能用「刪除版本」功能？ | 這個人能不能碰「這一份」文件？ |
| 依據 | 人員 → 群組 → 群組功能 → 功能 | 擁有者、部門、分享給所屬群組的紀錄 |
| 資料來源 | FSP_CORE | FSP_FILE_MANAGEMENT |
| 程式位置 | `Areas/Permission`（可抽換） | `Common`（屬於本系統，不抽換） |
| 使用方式 | `[RequireFunction(FunctionIds.xxx)]` | `IDocumentAccessService.EnsureAllowedAsync` |

兩者都通過才能執行。例如主管有刪除版本的功能，但仍不能刪除無權存取的文件版本。

## 功能權限如何運作

```text
apusers（人員）→ group_user（加入群組）→ group_functions（群組可用功能）→ functions（所有功能）
```

1. 選單與 API 都登錄在 `functions`，以 `id` 識別。按鈕直接使用對應 API 的編號，看得到按鈕就一定能呼叫該 API。
2. `group_functions` 記錄群組可用的 `function_id`。
3. 使用者登入後，取得所屬群組的功能。
4. 後端以 `[RequireFunction]` 檢查 API；前端以 `session.can(functionIds.xxx)` 決定選單和按鈕是否顯示。

**程式不可判斷群組名稱**（例如 `if 群組 == "主管"`），只能判斷功能編號。群組要調整權限時，改 `group_functions` 即可，不必改程式。

## 群組設定原則

群組依部門區分，例如「財務部－經辦」「財務部－主管」，以 `groups.group_department_id` 記錄所屬部門。若全公司共用一個「經辦」群組，分享給它等於所有部門的經辦都看得到。

經辦與主管是兩個獨立群組，一人只加入其中一個，不靠重疊加入來補功能。每個群組都要列出自己的完整功能，因此新增功能時，要分別決定兩個群組是否需要。

| 功能 | 經辦 | 主管 |
| :--- | :---: | :---: |
| 查詢、預覽、下載、分享 | ✓ | ✓ |
| 上傳、案件關聯 | ✓ | ✓ |
| 版本管理：查看版本、下載歷史版本、上傳新版本、刪除指定版本 | | ✓ |
| 授權 API（測試用） | | ✓ |

以上為測試帳號的設定，依規劃文件的使用者分工整理；正式內容以 `group_functions` 為準。

## 文件權限與分享

跨部門能否看到文件，不設功能編號，只由以下邏輯控制：

```text
1. 群組有這個功能？                       沒有 → 403
2. 是擁有者，或文件屬於我的部門？          是   → 允許（刪除版本另須有該功能）
3. 有分享給我的群組，未撤銷、未逾期，
   且授予這個操作？                       是   → 允許
4. 其他                                          → 403
```

- **分享對象是群組**，`document_share.recipient_id` 存放 `groups.group_number`。加入或離開群組後，能看到的文件會跟著改變。
- **被分享的群組可以再分享**，但不可授予自己沒有的權限，期限也不可更長。文件所屬部門的人不受此限制。
- 分享只開放該文件的查看、預覽、下載與再分享，不能改版、刪除或新增案件關聯。

| 情境 | 呼叫方式 |
| :--- | :--- |
| 單一文件的任何操作 | `EnsureAllowedAsync(documentId, action)` |
| 建立或更新分享前 | `EnsureCanShareAsync(documentId, 要授予的內容)` |
| 文件清單 | `GetScope()` 取得範圍，SQL 條件須與上述第 2、3 點一致 |

建立分享前，先查詢同一文件、同一群組是否已有 `is_deleted = 0` 的紀錄：有就更新，沒有才新增。因為允許再分享，不同的人可能分享給同一個群組。

## 授權管理：測試用

正式環境的群組與功能授權，由跨組共用的權限功能維護，本系統只讀取結果。人員四另做一個簡易版，方便開發時切換群組功能來測試。

| 項目 | 說明 |
| :--- | :--- |
| 後端 | `GrantsController`，標示 `[DevelopmentOnly]`，非開發環境回傳 404 |
| 前端 | 目前只有「測試身分」頁（`/dev-identity`），可查看權限與切換帳號；授權編輯畫面尚未製作 |
| 功能登錄 | `functions_TestSeed.sql`，與正式的 `functions_Seed.sql` 分開 |
| 資料庫 | 只能連自己的測試資料庫，**不可寫入跨組共用的 FSP_CORE** |

建議範圍（共三支 API）：

| API | 作用 |
| :--- | :--- |
| `GET /api/me/grants/query` | 列出群組，以及各群組可用的功能 |
| `POST /api/me/grants/insert` | 為群組新增功能 |
| `POST /api/me/grants/update` | 將群組的功能更新為指定清單 |

人員加入群組沒有對應的 API，測試時以 SQL 或 `DevUsers` 設定即可。

## 新增一個功能

| 步驟 | API | 按鈕或選單 |
| :--- | :--- | :--- |
| 1. `Api/sql/dml/functions_Seed.sql` | 加一列，類型 `api` | 選單加一列，類型 `menu`；按鈕沿用 API 的編號，不另外新增 |
| 2. 編號常數 | `Common/Security/FunctionIds.cs` | `Client/src/constants/functionIds.ts` |
| 3. 套用 | 方法加上 `[RequireFunction(FunctionIds.xxx)]` | `<v-btn v-if="session.can(functionIds.xxx)">` |
| 4. 測試群組 | `appsettings.filemanagement.Development.json` 的 `DevGroups` | 同左 |

隱藏按鈕只是畫面效果，對應的 API 一定要有 `[RequireFunction]`。測試會檢查每支 API 是否都已標示並登錄。

## 改接整合後的權限系統

其他三個 Area 不需要修改。

1. 新增一個類別，實作 `IUserPermissionProvider`：輸入員工代號，回傳部門、群組（編號、名稱、所屬部門）與可用功能編號。
2. 在 `Program.cs` 將 `AddPermissionArea(...)` 換成新的註冊。
3. 登入方式若也由新系統提供，修改 `SecurityServiceExtensions`，讓登入後產生相同的 Claim（見 `AppClaimTypes`）。
4. 前端選單需要 `GET /api/me`。保留 `MeController`（它不依賴本 Area 的資料存取），或修改前端 `store/session.ts` 改接新系統。
5. 確認不再使用後，移除 `Areas/Permission` 其餘內容與前端 `modules/permission`，並同步更新規格書與測試清單。
