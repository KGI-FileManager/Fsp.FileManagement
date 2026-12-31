# 待確認事項

[← 回到主目錄](README.md)

以下項目目前以暫行做法處理，定案後只需修改「影響位置」。

| # | 事項 | 暫行做法 | 影響位置 |
| :-- | :--- | :--- | :--- |
| 1 | 正式登入方式（AD、SSO 或帳密） | 開發環境使用測試帳號；其他環境無法啟動 | `SecurityServiceExtensions` |
| 2 | 功能編號（`functions.id`）的正式範圍 | 暫用 3000～3404 | `FunctionIds.cs`、`functionIds.ts`、`functions_Seed.sql`、`DevGroups` |
| 3 | 同部門是否可存取彼此文件 | 可以；刪除版本另需群組具備刪除功能 | `DocumentAccessService` |
| 4 | 撤銷分享時，由該分享再分享出去的紀錄是否一併失效 | 尚未處理，各筆分享獨立；若要連帶撤銷，`document_share` 須增加來源分享欄位 | Share Area、`document_share` |
| 5 | 規劃文件與規格書的 API 路徑不同 | 依規格書 | 各 Controller、`AreaBoundaryTests` |
| 6 | 是否另設管理者後台 | 不另設；同一網站依功能權限顯示選單 | `Client/src/modules/*/routes.ts` |
| 7 | 分享時如何取得群組清單 | 規格書沒有對應的 API，尚未提供 | 跨組共用的權限功能，或由 Permission Area 提供 |
| 8 | 檔案類型、大小與筆數上限 | 單檔 10 MB、單批合計 10 MB、5 筆；pdf、docx、xlsx、jpg、jpeg | `FileRules` 組態 |
| 9 | 換行格式：程式規範寫 LF，`.editorconfig` 範本寫 CRLF | 採 LF | `.editorconfig`、`.gitattributes` |
| 10 | .NET 8 已於 2026-11-10 結束支援，是否需要升級計畫 | 依需求採 .NET 8 | `global.json`、`Directory.Build.props` |
| 11 | 員工調部門後，能否存取自己先前上傳的文件（延伸需求） | 可以 | `DocumentAccessService.IsOwnerOrSameDepartment`、清單查詢 SQL |
| 12 | 規範要求 `sql/ddl` 目錄與 DDL 還原語法 | 依小組決定不放，改以資料庫備份交付 | `Api/sql/` |
| 13 | 上傳同名檔案時，是否自動成為新版本 | 尚未處理，會建立另一份文件；兩版靜態頁的做法是自動加版。經辦沒有版本管理，須決定他們如何更新文件 | 上傳 API、`UploadService` |
| 14 | 主管是否可以上傳新版本 | 可以；經辦不可使用任何版本管理功能 | `DevGroups`、`group_functions` |
| 15 | 刪除最後一個版本時，文件如何處理 | 文件一併軟刪除，並從清單移除 | sd-api-204、`VersionDialog.vue` |

若正式登入採 Cookie，所有 POST 端點須加上防偽權杖（Antiforgery）驗證。
