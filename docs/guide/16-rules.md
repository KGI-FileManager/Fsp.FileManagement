# 規範與協作

[← 回到主目錄](README.md)

架構已依 docs 規範比對，資料表設計不在範圍內。比對方式是檢查程式碼，編譯與測試結果須在本機確認。

## 寫程式時要遵守

| 範圍 | 規定 |
| --- | --- |
| 資料存取 | 使用 ADO.NET，不可用 Entity Framework 或 Dapper |
| SQL | 獨立 `.sql` 檔、使用參數、資料表寫完整名稱並取別名 |
| SQL 禁用 | Stored Procedure、Trigger、Function、`SELECT *`、`NOLOCK`、`BEGIN TRANSACTION`、UTC 時間 |
| C# 命名 | 非同步方法以 `Async` 結尾並接收 `CancellationToken`，私有欄位以 `_` 開頭 |
| 註解 | 每個檔案開頭與每行程式都要有繁體中文註解，見下方說明 |
| 時間 | 使用 `DateTime.Now` 與 `GETDATE()` |
| 日誌 | 使用 `ILogger`，不可記錄密碼或個人敏感資料 |
| 前端 | 頁面與元件不直接呼叫 Axios、不使用 `any`、沿用企業配色、只用 Vuetify 樣式 |
| .NET 8 | 不可使用較新版本才有的語法與功能，見下方說明 |
| 機密 | 密碼與金鑰放環境變數，不可寫進檔案 |

## 註解規則

**一、檔案開頭要說明這個檔案。** 固定五個項目：

```csharp
// ============================================================================
// 檔案：DocumentCaseRepository.cs
// 用途：這個檔案負責什麼
// 說明：怎麼運作
// 使用：誰會使用它
// 注意：修改時要小心什麼
// ============================================================================
```

SQL 的開頭使用 `/* … */`，並保留規範要求的 `<Process>` 區塊。

**二、每行程式都要有註解。**

- 短的寫在行尾；太長時寫在上一行。
- 公開的類別、方法、屬性使用 `/// <summary>`，Swagger 會顯示這些文字。
- 只有括號的行不需要註解。
- 寫「為什麼」或「作用」，不要只翻譯程式。

```csharp
// 不好：把 count 加 1
// 較好：重試次數加 1，超過三次就放棄
```

**三、各種檔案的寫法。**

| 檔案 | 註解符號 |
| --- | --- |
| `.cs`、`.ts` | `//` |
| `.vue`、`.csproj`、`.props` | `<!-- -->`；`.vue` 的程式區使用 `//` |
| `.sql` | 開頭用 `/* */`，每行用 `--` |
| `.yml`、`Dockerfile`、`nginx.conf`、`.env` | `#` |
| `appsettings*.json`、`global.json` | `//`，寫在設定的上一行 |
| `package.json`、`.sln`、`.slnLaunch` | 格式不支援註解，說明寫在[每個檔案的用途](04-files.md) |

`.editorconfig` 不支援行尾註解，因此以每一組設定上方的標題說明。

修改程式時要一起修改註解。過期的註解比沒有註解更容易造成誤解。

## .NET 8 沒有的功能

網路上的範例可能是為 .NET 9 或 .NET 10 寫的，以下寫法在本專案無法編譯：

| 不可使用 | 改用 |
| --- | --- |
| `AddOpenApi()`、`MapOpenApi()` | `AddSwaggerGen()`、`UseSwagger()`（已設定） |
| `Guid.CreateVersion7()` | `Guid.NewGuid()` |
| `Convert.ToHexStringLower(...)` | `Convert.ToHexString(...).ToLowerInvariant()` |
| `CountBy`、`AggregateBy`、`Index()` | `GroupBy`、`Select((item, index) => ...)` |
| `System.Threading.Lock` | `object` 搭配 `lock` |
| 屬性中的 `field` 關鍵字、`extension` 區塊 | 一般私有欄位、一般擴充方法 |

安裝 `Microsoft.AspNetCore.*` 或 `Microsoft.Extensions.*` 套件時，選擇 `8.0.x` 版本。

## 新增一個功能編號

選單與 API 都要登錄在 `functions` 資料表，按鈕沿用 API 的編號。目前編號 3000～3404 為暫定值。

1. 在 `sql/dml/functions_Seed.sql` 加一列。
2. 編號加到後端 `Common/Security/FunctionIds.cs`；畫面會用到時，也加到前端 `constants/functionIds.ts`。
3. API 加上 `[RequireFunction(...)]`；按鈕加上 `v-if="session.can(...)"`。
4. 在開發設定檔的 `DevGroups` 與前端 `mock/mockApi.ts` 加入編號，經辦與主管要分別決定。

## Git 流程

`main` 隨時要能執行，不可直接推送。一條分支只做一至兩支 API，完成就合併。

```powershell
git switch main
git pull
git switch -c feature/upload-documents

# 開發完成後
git add .
git commit -m "feat(upload): 新增多檔上傳"
git fetch origin
git merge origin/main
git push -u origin feature/upload-documents
```

接著在 GitHub 建立 Pull Request，自動檢查通過且一人核准後合併。

## 與規範寫法不同之處

| 項目 | 規範 | 本專案 | 原因 |
| --- | --- | --- | --- |
| 方案檔 | 使用 `.slnx` | 使用 `.sln` | .NET 8 的指令工具不支援 `.slnx` |
| 建表 SQL | 放在 `sql/ddl`，附還原語法 | 不放，以資料庫備份交付 | 小組決定 |
| SQL 位置 | 集中在 `src/sql` | 放在各 Area 的 `sql` | 讓組員的檔案集中，減少合併衝突 |
| 換行格式 | 程式規範寫 LF，`.editorconfig` 範本寫 CRLF | LF | 規範彼此不一致，採程式規範 |
| 尚未完成的功能 | 交付時須完整實作 | 未完成的 API 回傳 501 | 起始專案，由各組員補完後移除 |

還沒有決定的項目見[待確認事項](18-open-questions.md)。
