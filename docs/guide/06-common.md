# 共用部分

[← 回到主目錄](README.md)

共用部分已經寫好，組員直接呼叫即可。需要修改時，另開 `common/` 分支，並先通知全組。

## 專案最外層

| 位置 | 用途 | 平常要改嗎 |
| --- | --- | --- |
| `src/Fsp.FileManagement.Api` | 後端專案 | 改自己的 Area |
| `src/Fsp.FileManagement.Client` | 前端專案 | 改自己的元件、api 與 service |
| `tests/Fsp.FileManagement.Tests` | 後端單元測試 | 新增自己的測試 |
| `docs` | 本手冊、權限說明、安裝項目、待確認事項 | 規則有變時更新 |
| `.github` | 自動檢查、PR 範本、審查人設定 | 由管理者設定 |
| `Fsp.FileManagement.sln` | 用 Visual Studio 開啟的方案檔 | 不用 |
| `.editorconfig`、`.gitattributes`、`nuget.config`、`global.json`、`Directory.Build.props` | 統一排版、換行、套件來源與 .NET 版本 | 不用 |

## 後端 Api

| 位置 | 用途 |
| --- | --- |
| `Program.cs` | 啟動程式，依序載入設定、共用元件、權限和各 Area |
| `config/` | 設定檔。基礎設定放 `appsettings.filemanagement.json`，開發用設定放 `.Development.json` |
| `Areas/` | 四位組員的程式 |
| `Common/` | 後端共用程式，見下表 |
| `sql/dml/` | 由人手動執行的 SQL，不會隨程式發佈 |
| `Properties/launchSettings.json` | 本機啟動的網址與環境 |
| `Dockerfile` | 部署時打包用，開發時用不到 |

## 後端 Common 的資料夾

| 資料夾 | 用途 | 主要檔案 |
| --- | --- | --- |
| `Abstractions` | 共用介面，組員的 Service 從這裡取用功能 | `ICurrentUser`、`IDocumentAccessService`、`IFileStorage`、`IFileValidator` |
| `Models` | 共用資料格式 | `ApiResponse`、`AppException`、`ErrorCodes` |
| `Security` | 登入身分與功能權限 | `FunctionIds`、`RequireFunctionAttribute`、`DevAuthHandler` |
| `Services`、`Repository` | 判斷「這份文件能不能存取」 | `DocumentAccessService`、`DocumentAccessRepository` |
| `Database` | 開啟資料庫連線、讀取 `.sql` 檔 | `ISqlConnectionFactory`、`ISqlFileReader` |
| `Files` | 存取實體檔案、檢查檔案類型 | `LocalFileStorage`、`FileValidator` |
| `Middlewares`、`Filters` | 處理追蹤碼，把錯誤轉成統一格式 | `ApiExceptionHandler`、`RequestContextMiddleware` |
| `Configuration` | 對應設定檔的類別 | `FileRuleOptions`、`DatabaseOptions` |
| `Extensions` | 註冊共用元件 | `CommonServiceExtensions`、`ValidatorExtensions` |
| `sql` | 共用權限檢查用的 SQL | `document-access_GetFacts.sql` |

## 最常用的共用功能

| 我想要 | 使用 |
| --- | --- |
| 知道目前登入的人、部門或群組 | `ICurrentUser` |
| 限制 API 只有某些群組能用 | `[RequireFunction(FunctionIds.xxx)]` |
| 確認這個人能不能操作某份文件 | `IDocumentAccessService.EnsureAllowedAsync(文件編號, 操作)` |
| 建立或再分享前，確認沒有超過自己的權限 | `IDocumentAccessService.EnsureCanShareAsync(...)` |
| 取得文件清單的可見範圍 | `IDocumentAccessService.GetScope()` |
| 檢查副檔名、大小與檔案內容 | `IFileValidator.ValidateAsync(...)` |
| 儲存或讀取實體檔案 | `IFileStorage` |
| 取得防重複送出的識別碼 | `IRequestContext.IdempotencyKey` |
| 回報錯誤 | `throw AppException.Validation(...)`、`Forbidden(...)`、`NotFound(...)` |
| 回傳成功結果 | `return ApiResponse.Ok(資料)` |

所有 API 都回傳相同格式（下載檔案除外）：

```json
{
  "success": true,
  "errorCode": "",
  "message": "",
  "data": {},
  "fieldErrors": null,
  "traceId": "..."
}
```

## 共用功能的詳細說明

### 目前登入的人：`ICurrentUser`

提供員工代號、部門代號、群組編號，以及 `HasFunction(功能編號)`。在 Service 的建構子加入即可使用。

不要從前端接收「我是誰」。前端送來的員工代號可以被修改，登入者一律從 `ICurrentUser` 取得。

### 文件權限：`IDocumentAccessService`

| 方法 | 什麼時候用 | 不通過時 |
| --- | --- | --- |
| `EnsureAllowedAsync(文件, 操作)` | 預覽、下載、改版、刪除、案件關聯之前 | 403；文件不存在時 404 |
| `EnsureCanShareAsync(文件, 要授予的內容)` | 建立或更新分享之前 | 403 |
| `GetScope()` | 查詢清單時，當作 SQL 條件 | 不會擲回錯誤 |

### 檢查檔案：`IFileValidator`

依序檢查副檔名、是否為空檔案、大小、實際內容。通過時回傳 `null`，不通過時回傳可以直接顯示的訊息。

檢查完後會把檔案內容移回開頭，因此可以接著儲存。

### 儲存檔案：`IFileStorage`

| 方法 | 說明 |
| --- | --- |
| `SaveAsync(識別碼, 副檔名, 內容)` | 儲存後回傳相對路徑，把它存進資料庫 |
| `OpenRead(路徑)` | 開啟檔案，直接交給 `File(...)` 回傳 |
| `Delete(路徑)` | 只在上傳失敗需要清除時使用，**使用者刪除文件時不可呼叫** |

### 檢核欄位：`EnsureValidAsync`

檢核規則寫在 `Validators`，Service 只需要一行：

```csharp
// 不通過時擲回 400，並附上每個欄位的錯誤
await _validator.EnsureValidAsync(request, cancellationToken);
```

### 資料庫：`ISqlConnectionFactory` 與 `ISqlFileReader`

前者開啟連線，後者讀取 `.sql` 檔案。連線要用 `await using`，離開方法時會自動關閉；忘記關閉時，連線會逐漸用完。

### 統一回應：`ApiResponse` 與 `AppException`

成功使用 `ApiResponse.Ok(資料)`，失敗直接擲回 `AppException`。不需要自己組成錯誤格式，也不需要在 Controller 寫 `try / catch`。

## 設定檔

| 設定 | 用途 |
| --- | --- |
| `Database:ConnectionString` | 資料庫連線 |
| `FileStorage:RootPath` | 檔案儲存位置 |
| `FileRules` | 上傳的副檔名、大小與數量限制 |
| `DevAuth:DefaultUserId` | 開發時預設的測試帳號 |
| `Permission:UseDatabase` | `false` 使用測試帳號，`true` 從 FSP_CORE 讀取 |
| `Permission:DevGroups`、`DevUsers` | 測試群組與測試帳號 |

前端的共用部分見[前端設計](13-frontend.md)。
