# 一次請求的完整過程

[← 回到主目錄](README.md)

這一頁用「開啟上傳視窗，取得上傳規則」說明資料如何傳遞。這支 API 已經完成，可以對照程式閱讀，或設定中斷點逐步執行。

## 全部流程

```text
前端
 1. UploadDialog.vue     使用者開啟上傳視窗
 2. uploadService.ts     loadUploadRules()
 3. uploadApi.ts         決定網址：/upload/documents/upload-rules/query
 4. client.ts            加上 /api 與追蹤碼，送出請求
        │
        ▼
 5. Vite 或 Nginx        把 /api 轉送到後端
        │
        ▼
後端（Program.cs 排好的順序）
 6. RequestContextMiddleware   讀取追蹤碼
 7. UseExceptionHandler        之後發生任何錯誤，都由它處理
 8. DevAuthHandler             從 Cookie 得知是誰，並取得他的功能編號
 9. RequireFunctionHandler     檢查有沒有功能 3102，沒有就回傳 403
10. UploadController           呼叫 Service
11. UploadService              從設定取得規則
12. ApiResponse.Ok(...)        包成統一格式
13. TraceIdResultFilter        填入追蹤碼
        │
        ▼
前端
14. client.ts            取出 data
15. toResult.ts          轉成 { ok: true, data }
16. UploadDialog.vue     顯示「最多 5 個，單檔 10 MB」
```

## 需要資料庫的請求

以 `/api/me` 為例。啟用資料庫後，第 11 步會再往下走：

```text
MeController
  ↓
UserPermissionService            帳號存在嗎？有沒有離職？
  ↓
UserProfileRepository            開啟連線、依序執行三個 SQL
  ↓
sd-api-401_GetUser.sql           員工資料
sd-api-401_GetUserGroups.sql     所屬群組
sd-api-401_GetUserFunctions.sql  可用功能
```

## 需要檢查文件權限的請求

以「新增案件關聯」為例，Service 內固定有三步：

```csharp
// 第一步：檢查輸入，不通過回傳 400
await _addCaseValidator.EnsureValidAsync(request, cancellationToken);
// 第二步：檢查能不能操作這份文件，不通過回傳 403 或 404
await _documentAccessService.EnsureAllowedAsync(request.DocumentId, DocumentAction.LinkCase, cancellationToken);
// 第三步：執行功能（由人員一完成）
```

`EnsureAllowedAsync` 不通過時會直接擲回例外，後面的程式不會執行，所以不需要寫 `if`。

## 發生錯誤時

```text
Service:  throw AppException.NotFound("文件不存在或已刪除")
   ↓      Controller 不處理，直接往外傳
ApiExceptionHandler:  HTTP 404 與下列內容
```

```json
{
  "success": false,
  "errorCode": "NOT_FOUND",
  "message": "文件不存在或已刪除",
  "data": null,
  "fieldErrors": null,
  "traceId": "3f2a..."
}
```

```text
client.ts      → 轉成 ApiError
toResult.ts    → 轉成 { ok: false, error }
畫面           → AlertMessage 顯示訊息
```

## 狀態碼的意思

| 狀態碼 | 意思 | 錯誤代碼 | 在哪裡產生 |
| --- | --- | --- | --- |
| 200 | 成功 | 無 | `ApiResponse.Ok` |
| 400 | 輸入的資料有誤，`fieldErrors` 會說明欄位 | `VALIDATION_ERROR` | 檢核器、`AppException.Validation` |
| 401 | 沒有登入 | `UNAUTHENTICATED` | 登入檢查 |
| 403 | 已登入但沒有權限 | `FORBIDDEN` | 功能權限或文件權限 |
| 404 | 查無資料 | `NOT_FOUND` | `AppException.NotFound` |
| 500 | 未預期的錯誤，詳細內容只寫在日誌 | `UNEXPECTED_ERROR` | `ApiExceptionHandler` |
| 501 | 功能還沒有實作 | `NOT_IMPLEMENTED` | `AppException.NotImplemented` |

## 用追蹤碼找問題

前端每次送出請求都會產生追蹤碼，後端會寫入日誌，並放在回應的 `traceId`。使用者回報問題時，用追蹤碼搜尋日誌，就能找到同一次請求的所有紀錄。

## 後端啟動時做了什麼

`Program.cs` 分成兩段：

1. **註冊：** 讀取設定，並告訴 .NET 每個介面使用哪個實作。
2. **排列順序：** 決定請求要依序經過哪些步驟。

順序不能任意調換。例如必須先知道「是誰」（`UseAuthentication`），才能判斷「能不能用」（`UseAuthorization`）。
