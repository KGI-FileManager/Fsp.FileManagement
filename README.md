# 檔案管理平台（Fsp.FileManagement）

ASP.NET Core 8 Web API、Vue 3 + TypeScript + Vuetify + Axios、SQL Server（ADO.NET）。

文件都從[開發手冊主目錄](docs/guide/README.md)開始，常用的頁面：

- [系統功能](docs/guide/01-overview.md)、[設計方式](docs/guide/02-design.md)
- [安裝與啟動](docs/guide/03-start.md)
- [每個檔案的用途](docs/guide/04-files.md)
- [權限設計](docs/guide/12-permission-design.md)
- [改用 .NET 8 的內容](docs/guide/17-upgrade-net8.md)
- 分支與開發流程：[CONTRIBUTING.md](CONTRIBUTING.md)

.NET 8 已於 2026-11-10 結束支援，上線前請先確認是否需要升級計畫。

## 專案結構

```text
src/
├─ Fsp.FileManagement.Api/          後端專案（http://localhost:5090）
│  ├─ Areas/
│  │  ├─ Upload/                    人員一
│  │  ├─ Edit/                      人員二
│  │  ├─ Share/                     人員三
│  │  └─ Permission/                人員四
│  │     └─ Controllers、Services、Repository、Models、sql …
│  ├─ Common/                       後端共用：介面、回應格式、資料庫連線、檔案儲存與檢核
│  ├─ config/
│  └─ sql/                          手動執行的 SQL（功能清單），不隨程式發佈
└─ Fsp.FileManagement.Client/       前端專案，純 Vue（http://localhost:5173）
   ├─ src/
   │  ├─ modules/
   │  │  ├─ documents/              文件管理中心，四人共用一個頁面，各自負責自己的元件
   │  │  └─ permission/             測試身分頁，只在開發環境出現
   │  └─ api、components、layouts、router、store …   前端共用
   ├─ mock/                         模擬後端，後端未完成時測試畫面用
   └─ tests/e2e/
tests/Fsp.FileManagement.Tests/
```

```text
瀏覽器 → Client（5173）─ /api/* 轉送 → Api（5090）→ SQL Server、檔案伺服器
```

開發時由 Vite 轉送 `/api`，部署時由 Nginx 或 IIS 轉送。後端以 `[Area]` 區分四位組員。前端只有一個主頁面，因此共用 `modules/documents`，以元件、api 與 service 檔案分工。

**Area 之間不可直接使用彼此的程式。** 需要對方能力時，把介面放到 `Common`，由對方實作。`Common` 也不依賴任何 Area，因此 `Permission` 可以整塊抽換，見 [docs/guide/12-permission-design.md](docs/guide/12-permission-design.md)。

## 已實作 API

編號為暫編。「完成」以外的端點已建好路由與權限，呼叫時回傳 501。

| 編號 | Method | Endpoint | 負責 | 狀態 |
| :--- | :--- | :--- | :--- | :--- |
| sd-api-101 | POST | /api/upload/documents/post | 人員一 | 待實作 |
| sd-api-102 | GET | /api/upload/documents/upload-rules/query | 人員一 | 完成 |
| sd-api-103 | GET | /api/upload/upload-batches/query | 人員一 | 待實作 |
| sd-api-104 | GET | /api/upload/documents/query | 人員一 | 待實作 |
| sd-api-105 | POST | /api/upload/documents/update | 人員一 | 待實作 |
| sd-api-201 | POST | /api/edit/documents/versions/upload | 人員二 | 待實作 |
| sd-api-202 | GET | /api/edit/documents/versions/query | 人員二 | 待實作 |
| sd-api-203 | GET | /api/edit/documents/versions/download/history | 人員二 | 待實作 |
| sd-api-204 | POST | /api/edit/documents/versions/delete | 人員二 | 待實作 |
| sd-api-301 | GET | /api/share/documents | 人員三 | 待實作 |
| sd-api-302 | GET | /api/share/documents/preview | 人員三 | 待實作 |
| sd-api-303 | GET | /api/share/documents/download | 人員三 | 待實作 |
| sd-api-304 | POST | /api/share/documents/shares/settings | 人員三 | 待實作 |
| sd-api-305 | GET | /api/share/documents/shares/history | 人員三 | 待實作 |
| sd-api-306 | POST | /api/share/delete | 人員三 | 待實作 |
| sd-api-401 | GET | /api/me | 人員四 | 完成 |
| sd-api-402 | GET | /api/me/grants/query | 人員四 | 待實作（測試用） |
| sd-api-403 | POST | /api/me/grants/insert | 人員四 | 待實作（測試用） |
| sd-api-404 | POST | /api/me/grants/update | 人員四 | 待實作（測試用） |

回應格式（檔案串流除外）：

```json
{ "success": true, "errorCode": "", "message": "", "data": {}, "fieldErrors": null, "traceId": "..." }
```

sd-api-204 刪除的是**指定版本**，請求須包含 `documentId` 與 `versionNumber`。

識別碼對外一律為字串，前端不必知道資料庫型別，也避免長數字在 JavaScript 失去精度。

## 共用元件

| 介面 | 用途 |
| :--- | :--- |
| `[RequireFunction]` | 標示 API 所需的功能編號 |
| `IUserPermissionProvider` | 權限來源的唯一接點，可抽換 |
| `ICurrentUser` | 目前員工、部門、功能權限 |
| `IDocumentAccessService` | 單一文件權限檢查、再分享範圍檢查、清單可見範圍 |
| `IFileStorage` | 實體檔案存取 |
| `IFileValidator` | 首次上傳與改版共用的檔案檢核 |
| `IRequestContext` | X-Trace-Id、Idempotency-Key |
| `ISqlConnectionFactory`、`ISqlFileReader` | 開啟連線、讀取 `.sql` |
| `AppException` | 業務錯誤，自動轉為統一回應 |

## 資料庫

- `FSP_CORE`：既有身分與權限資料，只由 Permission Area 讀取。功能清單的登錄 SQL 在 `Api/sql/dml/functions_Seed.sql`。
- `FSP_FILE_MANAGEMENT`：文件資料。資料表結構以資料庫備份交付，不放在本專案。
- 程式使用的 SQL 放在各 Area 的 `sql/[api編號]_[用途]/`，建置時自動複製。

## 組態設定

| 節點 | 說明 |
| :--- | :--- |
| `Database:ConnectionString` | 含密碼時以環境變數 `Database__ConnectionString` 提供 |
| `FileStorage:RootPath` | 本機資料夾或 UNC 路徑，不可在 wwwroot 下 |
| `FileRules` | 副檔名白名單、單檔大小、單批總容量、筆數；目前為暫定值 |
| `Permission:UseDatabase` | `false` 使用測試群組與帳號（免資料庫），`true` 讀取 FSP_CORE |
| `Permission:DevGroups`、`DevUsers` | 開發用的群組功能與帳號，結構比照資料庫 |

測試帳號只在 Development 有效，切換網址為 `/api/dev/login/staff01`、`manager01`、`staff02`。非 Development 環境在正式登入完成前會刻意無法啟動。

## 建置與測試

第一次使用請先看 [docs/guide/03-start.md](docs/guide/03-start.md)。Visual Studio 選擇啟動設定「前端＋後端」後按 F5，或開兩個終端機：

```powershell
# 一、後端
dotnet run --project src/Fsp.FileManagement.Api

# 二、前端
cd src/Fsp.FileManagement.Client
npm install
npm run dev
```

只測試畫面、不啟動後端時，改用 `npm run dev:mock`。

- 網站：http://localhost:5173
- Swagger：http://localhost:5090/swagger
- 切換主管帳號：http://localhost:5173/api/dev/login/manager01

```powershell
dotnet test tests/Fsp.FileManagement.Tests
cd src/Fsp.FileManagement.Client
npm run type-check
npx playwright install chromium
npm run test:e2e
```

## 測試案例索引

見 [tests/Fsp.FileManagement.Tests/README.md](tests/Fsp.FileManagement.Tests/README.md)；前端案例在 `src/Fsp.FileManagement.Client/tests/e2e/`。
