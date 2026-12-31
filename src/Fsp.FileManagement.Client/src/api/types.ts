// ============================================================================
// 檔案：src/api/types.ts
// 用途：定義後端統一的回應格式，須與後端 Common/Models/ApiResponse.cs 一致。
// 說明：後端每個回應都有 success、data、errorCode 等固定欄位
// 使用：client.ts 與 apiError.ts
// 注意：後端 ApiResponse.cs 修改時要同步調整
// ============================================================================

/** 所有 API 的回應格式（下載檔案除外）；T 是實際資料的型別。 */
export interface ApiResponse<T> {
  success: boolean; // 是否成功
  errorCode: string; // 錯誤代碼；成功時為空字串
  message: string; // 後端提供的訊息
  data: T; // 實際資料
  fieldErrors: Record<string, string[]> | null; // 各欄位的錯誤；沒有時為 null
  traceId: string; // 追蹤碼，用來對應後端的日誌
}
