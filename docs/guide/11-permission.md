# 人員四（洪文彥）：Permission

[← 回到主目錄](README.md)

負責登入身分、讀取群組權限、共用權限規則與整合測試。後端改 `Areas/Permission` 以及 `Common` 中的權限程式，前端負責 `store/session.ts`、`constants/functionIds.ts` 與 `modules/permission`。

| API | 用途 | 進度 |
| --- | --- | --- |
| `GET /api/me` | 取得目前身分與可用功能 | 完成 |
| `GET /api/me/grants/query` | 測試用：查詢群組功能 | 待實作 |
| `POST /api/me/grants/insert` | 測試用：為群組新增功能 | 待實作 |
| `POST /api/me/grants/update` | 測試用：更新群組功能 | 待實作 |

## 兩種權限

|  | 功能權限 | 文件權限 |
| --- | --- | --- |
| 判斷什麼 | 能不能用「刪除版本」功能 | 能不能碰「這一份」文件 |
| 依據 | 人員、群組、群組功能 | 擁有者、部門、分享 |
| 程式位置 | `Areas/Permission` | `Common/Services/DocumentAccessService.cs` |
| 整合後 | 可換成跨組共用的權限系統 | 留在本系統 |

程式只判斷功能編號，不可判斷群組名稱是「主管」或「經辦」。

## 經辦與主管的功能

| 功能 | 編號 | 經辦 | 主管 |
| --- | --- | --- | --- |
| 開啟文件管理中心 | 3010 | 可以 | 可以 |
| 上傳、案件關聯 | 3101～3105 | 可以 | 可以 |
| 版本管理 | 3201～3204 | 不可以 | 可以 |
| 查詢、預覽、下載、分享 | 3301～3306 | 可以 | 可以 |
| 授權 API（測試用） | 3402～3404 | 不可以 | 可以 |

測試帳號的設定在 `config/appsettings.filemanagement.Development.json` 的 `DevGroups`。前端按鈕直接使用 API 的編號，看得到按鈕就一定能呼叫該 API。

模擬模式（`npm run dev:mock`）另有一份設定在 `mock/mockApi.ts`，調整權限時兩邊要一起改。

## 資料夾內已有的檔案

| 檔案 | 作用 |
| --- | --- |
| `Controllers/MeController.cs` | 範例：Controller 呼叫 Service 並回傳結果 |
| `Services/UserPermissionService.cs` | 範例：確認帳號可用，提供使用者權限 |
| `Repository/UserProfileRepository.cs` | 範例：執行三個 `.sql` 並組成一筆資料 |
| `Repository/DevUserProfileRepository.cs` | 從設定檔讀取測試帳號，不需資料庫 |
| `sql/sd-api-401_me/` | 範例：查詢員工、群組與功能的 SQL |
| `Controllers/GrantsController.cs` | 測試用的群組授權 API，目前回傳 501 |
| `Filters/DevelopmentOnlyAttribute.cs` | 讓測試用 API 在正式環境回傳 404 |
| `Configuration/PermissionOptions.cs` | 對應設定檔的測試群組與帳號 |
| `Extensions/PermissionServiceExtensions.cs` | 決定讀資料庫或測試設定 |
| 前端 `store/session.ts` | 前端唯一的權限來源，提供 `session.can(...)` |
| 前端 `DevIdentityPage.vue` | 「測試身分」頁，查看權限與切換帳號，只在開發時出現 |

## 改用資料庫的權限資料

1. 確認功能編號後，在 FSP_CORE 執行 `sql/dml/functions_Seed.sql`。
2. 在 `group_functions` 設定各群組可用的功能。
3. 將開發設定檔的 `Permission:UseDatabase` 改為 `true`。
4. 以真實的員工代號開啟 `/api/dev/login/員工代號` 測試。

`functions_TestSeed.sql` 與 `grants` API 只能用在自己的測試資料庫，不可連到跨組共用的 FSP_CORE，否則會改到其他組的權限。

## 換成整合後的權限系統

1. 新增一個實作 `IUserPermissionProvider` 的類別：輸入員工代號，回傳部門、群組與功能編號。
2. 在 `Program.cs` 把 `AddPermissionArea(...)` 換成新的註冊。
3. 登入方式若也改變，修改 `Common/Extensions/SecurityServiceExtensions.cs`。

其他三位組員的程式不需要修改。正式登入完成前，後端在非開發環境會刻意無法啟動。

## 登入身分怎麼產生

每次請求都會執行 `DevAuthHandler`：

1. 從 Cookie 讀取測試帳號，沒有時使用 `staff01`。
2. 透過 `IUserPermissionProvider` 取得部門、群組與功能編號。
3. 轉成 Claim，也就是附在這次請求上的身分資料。
4. 之後 `RequireFunctionHandler` 用它檢查功能，`ICurrentUser` 用它提供目前的使用者。

因為每次都重新讀取，修改群組功能後重新整理就會生效，不必重新登入。

## 文件權限的規則在哪裡

`Common/Services/DocumentAccessService.cs`，依序判斷：

1. 要刪除版本時，必須有功能 3204。
2. 是擁有者或同部門：允許。
3. 有有效分享：允許查看與再分享；預覽和下載看分享的設定。
4. 其他情況：拒絕。

修改規則時，三個地方要一起改：這個檔案、它的單元測試、人員三查詢清單的 SQL。

## 測試用的 grants API

目的是在開發時快速切換群組功能，不是正式的權限管理畫面。

| API | 建議做法 |
| --- | --- |
| `query` | 列出所有群組與各自的功能編號 |
| `insert` | 為群組新增一個功能；已存在時不重複新增 |
| `update` | 在同一個交易中，把群組的功能更新為指定的清單 |

執行前要確認連線的是自己的測試資料庫。這三支 API 都標示了 `[DevelopmentOnly]`，正式環境會回傳 404。

## 完成的標準

- [ ] `UseDatabase` 改為 `true` 後，四種身分的權限仍然正確
- [ ] 已離職的帳號無法使用
- [ ] grants API 在非開發環境回傳 404
- [ ] 依[測試](14-testing.md)的「手動測試權限」走過一次

更完整的權限說明見[權限設計](12-permission-design.md)。
