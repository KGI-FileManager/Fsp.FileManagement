// ============================================================================
// 檔案：src/modules/documents/api/uploadApi.ts
// 用途：上傳相關的 API 路徑（人員一）。只負責呼叫，不處理畫面與錯誤訊息。
// 說明：一個方法對應一支 API
// 使用：uploadService.ts
// 注意：路徑須與後端 UploadController.cs 一致
// ============================================================================

import { getData, postForm } from "@/api/client"; // 共用的 API 呼叫方法
import type { UploadRules } from "../types"; // 上傳規則的格式

/** 取得上傳規則（sd-api-102，後端已完成）。 */
export function getUploadRules(): Promise<UploadRules> {
  return getData<UploadRules>("/upload/documents/upload-rules/query"); // GET 查詢
}

/** 多檔上傳（sd-api-101）。 */
export function uploadDocuments(form: FormData, idempotencyKey: string): Promise<void> {
  // Idempotency-Key 相同代表是同一次上傳，後端可藉此避免重複建立文件。
  return postForm<void>("/upload/documents/post", form, { "Idempotency-Key": idempotencyKey });
}
