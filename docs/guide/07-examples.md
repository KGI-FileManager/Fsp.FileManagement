# 範例程式與寫法

[← 回到主目錄](README.md)

照著範例複製，再改成自己的功能。為什麼要分成這些步驟，見[設計方式](02-design.md)的「每個 Area 內再分層」。專案內有三個範例：

| 範例 | 位置 | 示範什麼 |
| --- | --- | --- |
| 查詢資料庫 | `Areas/Permission` 的 `/api/me` | 從 Controller 到 SQL 的完整流程 |
| 檢核與權限 | `Areas/Upload` 的 `UploadService.AddCaseAsync` | 檢核輸入、檢查文件權限的順序；寫入資料庫的部分待人員一完成 |
| 畫面 | `modules/documents` 的版本管理 | 從元件到 API 的完整流程，包含載入中、錯誤、確認與通知 |

## Area 內每個資料夾的用途

資料夾依需要建立，不必一次全開。

| 資料夾 | 放什麼 | 不可以做什麼 |
| --- | --- | --- |
| `Controllers` | API 路徑、功能編號、呼叫 Service | 寫商業邏輯或查資料庫 |
| `Models` | 請求與回應的資料格式 |  |
| `Validators` | 欄位檢核，例如必填、長度 | 查資料庫 |
| `Abstractions` | 自己的 Service、Repository 介面 |  |
| `Services` | 商業邏輯、權限檢查、交易控制 | 直接寫 SQL |
| `Repository` | 執行 `.sql`，把結果轉成物件 | 寫商業邏輯 |
| `sql/[api編號]_[用途]` | 這支 API 使用的 `.sql` | 寫 Stored Procedure |
| `Extensions` | 註冊自己的 Service 與 Repository |  |

## 後端：完成一支 API

以下以「查詢文件的案件關聯」（sd-api-104）示範，類別與檔名為建議。

**步驟 1：SQL。** 放在 `Areas/Upload/sql/sd-api-104_document-cases/sd-api-104_GetCases.sql`。開頭要有註解，資料表用完整名稱並取別名。

```sql
/*
sd-api-104_GetCases.sql
查詢文件的案件關聯

<Process>
1. 依文件編號查詢未刪除的案件關聯。
</Process>
*/

SELECT -- 查詢以下欄位
    doccase.business_type, -- 業務種類
    doccase.business_number -- 業務流水號
FROM [FSP_FILE_MANAGEMENT].dbo.[document_case] AS doccase -- 案件關聯資料表
WHERE doccase.document_id = @document_id -- 指定的文件
    AND doccase.is_deleted = 0; -- 排除已刪除的資料
```

**步驟 2：Model。** 放在 `Models/DocumentCaseResponse.cs`。

```csharp
/// <summary>
/// 案件關聯回應。
/// </summary>
/// <param name="BusinessType">業務種類。</param>
/// <param name="BusinessNumber">業務流水號。</param>
public sealed record DocumentCaseResponse(string BusinessType, string BusinessNumber);
```

**步驟 3：Repository。** 介面 `IDocumentCaseRepository` 放在 `Abstractions`，實作放在 `Repository`。只負責讀寫資料，值一律用參數傳入。

```csharp
public async Task<IReadOnlyList<DocumentCaseResponse>> GetByDocumentAsync(
    string documentId, CancellationToken cancellationToken = default) // 文件識別碼與取消標記
{
    // 讀取 .sql 檔案的內容
    string sql = await _sqlFileReader.ReadAsync(
        "Areas/Upload/sql/sd-api-104_document-cases/sd-api-104_GetCases.sql", cancellationToken);

    await using SqlConnection connection = await _connectionFactory.OpenAsync(cancellationToken); // 開啟連線，結束時自動關閉
    await using var command = new SqlCommand(sql, connection); // 建立查詢指令
    command.Parameters.Add("@document_id", SqlDbType.NVarChar, 50).Value = documentId; // 以參數傳入，避免 SQL Injection

    var cases = new List<DocumentCaseResponse>(); // 存放查詢結果
    await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken); // 執行查詢
    while (await reader.ReadAsync(cancellationToken)) // 每次讀取一列
    {
        cases.Add(new DocumentCaseResponse( // 把一列資料轉成物件
            reader.GetString(reader.GetOrdinal("business_type")), // 業務種類
            reader.GetString(reader.GetOrdinal("business_number")))); // 業務流水號
    }

    return cases; // 交給 Service
}
```

**步驟 4：Service。** 固定順序是檢核輸入、檢查文件權限、執行功能。`AddCaseAsync` 示範了前兩步。記得在 Service 的建構子加入要使用的 Repository。

```csharp
public async Task<IReadOnlyList<DocumentCaseResponse>> GetCasesAsync(
    string documentId, CancellationToken cancellationToken = default)
{
    // 先檢查能不能查看這份文件，不通過時擲回 403
    await _documentAccessService.EnsureAllowedAsync(documentId, DocumentAction.View, cancellationToken);
    // 再查詢資料
    return await _caseRepository.GetByDocumentAsync(documentId, cancellationToken);
}
```

**步驟 5：註冊。** 在 `Extensions/UploadServiceExtensions.cs` 加一行。

```csharp
services.AddScoped<IDocumentCaseRepository, DocumentCaseRepository>(); // 註冊案件關聯的資料存取
```

**步驟 6：Controller。** 把原本回傳 501 的內容換成呼叫 Service，並把 `object` 換成實際的回應型別。

```csharp
[HttpGet("documents/query")] // 使用 GET，網址接在 Controller 的共同網址後面
[RequireFunction(FunctionIds.GetDocumentCases)] // 需要的功能編號
public async Task<ApiResponse<IReadOnlyList<DocumentCaseResponse>>> GetCasesAsync(
    [FromQuery] string documentId, CancellationToken cancellationToken)
{
    // 呼叫 Service，並包成統一格式
    return ApiResponse.Ok(await _uploadService.GetCasesAsync(documentId, cancellationToken));
}
```

**步驟 7：測試。** 每個 Service 至少一個成功情境、兩個失敗情境。寫法參考 `Unit/Services/UploadServiceTests.cs`。

```csharp
[Fact(DisplayName = "沒有文件權限時，應拒絕新增案件關聯")]
public async Task AddCaseAsync_WhenAccessIsDenied_ShouldThrowForbidden()
{
    // Arrange：準備資料與替身
    // Act：只執行一次要測的方法
    // Assert：確認結果
}
```

## 後端：一次寫入多筆資料

交易由 Service 控制，`.sql` 內不可寫 `BEGIN TRANSACTION`。同一個連線與交易要傳給每個 Repository 方法。

```csharp
await using SqlConnection connection = await _connectionFactory.OpenAsync(cancellationToken);
await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken); // 開始交易
try // 嘗試寫入
{
    await _repository.InsertBatchAsync(batch, connection, transaction, cancellationToken); // 寫入批次
    await _repository.InsertDocumentAsync(document, connection, transaction, cancellationToken); // 寫入文件
    await transaction.CommitAsync(cancellationToken); // 全部成功才確認
}
catch // 任何一步失敗
{
    await transaction.RollbackAsync(CancellationToken.None); // 全部還原
    throw; // 把錯誤往外傳
}
```

Repository 建立指令時要帶入交易：`new SqlCommand(sql, connection, transaction)`。

## 前端：完成一個功能

資料流固定為 `元件 → service → api → client.ts`。元件不可直接使用 Axios。以下以「查詢版本清單」為例，程式都在 `modules/documents`。

| 位置 | 放什麼 |
| --- | --- |
| `types.ts` | 資料格式 |
| `api/` | 只寫 API 路徑 |
| `services/` | 整理資料，把錯誤轉成畫面訊息 |
| `components/` | 彈窗或區塊，只處理顯示與操作 |
| `pages/` | 主頁面，把元件組合起來 |

**步驟 1：types。** 欄位名稱要和後端的回應一致。

```typescript
export interface DocumentVersion {
  versionNumber: number; // 版本號
  originalName: string; // 原始檔名
  createdByName: string; // 上傳的人
  createdAt: string; // 上傳時間
}
```

**步驟 2：api。**

```typescript
export function getVersions(documentId: string): Promise<DocumentVersion[]> {
  return getData<DocumentVersion[]>("/edit/documents/versions/query", { documentId }); // GET 查詢
}
```

| 方法 | 用在 |
| --- | --- |
| `getData` | 查詢資料 |
| `postData` | 送出 JSON |
| `postForm` | 送出含檔案的表單 |
| `getBlob` | 下載或預覽檔案 |

**步驟 3：service。** 用 `toResult` 包起來，成功得到 `ok: true`，失敗得到畫面訊息，不必自己寫 `try / catch`。

```typescript
export function loadVersions(documentId: string): Promise<Result<DocumentVersion[]>> {
  return toResult(async () => { // 失敗時自動轉成錯誤訊息
    const versions = await editApi.getVersions(documentId); // 呼叫 API
    return versions.map((version) => ({ ...version, createdAt: formatDateTime(version.createdAt) })); // 轉換日期格式
  });
}
```

**步驟 4：元件。** 外框使用 `BaseDialog`，至少處理載入中、錯誤、沒有資料與成功。

```typescript
async function load(): Promise<void> {
  loading.value = true; // 顯示載入中
  error.value = null; // 清除上次的錯誤
  const result = await loadVersions(props.document.documentId); // 呼叫 service
  if (result.ok) versions.value = result.data; // 成功：更新畫面
  else error.value = result.error; // 失敗：顯示訊息
  loading.value = false; // 結束載入
}
```

**步驟 5：加上按鈕並開啟彈窗。** 在 `DocumentTable.vue` 的 `buttons` 加一列，沒有功能的人就不會看到：

```typescript
{ name: "version", label: "版本", functionId: functionIds.getVersions }, // 需要「查詢版本」功能
```

再到 `DocumentsPage.vue` 放入彈窗。使用 `v-if`，每次開啟都是全新的狀態：

```vue
<!-- 選擇「版本」時開啟；版本改變後重新查詢清單 -->
<VersionDialog v-if="action === 'version'" :document="selected" @close="closeDialog" @changed="load" />
```

**通知與確認。** 操作完成後顯示通知；刪除等重要操作先用 `ConfirmDialog` 確認。

```typescript
useSnackbarStore().show("新版本已上傳", "success"); // 顯示數秒後自動消失
```

隱藏按鈕只是畫面效果，後端 API 仍然必須標示 `[RequireFunction]`。

**程式註解。** 每個檔案開頭與每行程式都要有註解，規則見[規範與協作](16-rules.md)。
