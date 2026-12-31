// ============================================================================
// 檔案：src/modules/documents/api/editApi.ts
// 用途：版本與刪除相關的 API 路徑（人員二）。只負責呼叫，不處理畫面與錯誤訊息。
// 說明：一個方法對應一支 API
// 使用：editService.ts
// 注意：路徑須與後端 EditController.cs 一致
// ============================================================================

import { getBlob, getData, postData, postForm } from "@/api/client"; // 共用的 API 呼叫方法
import type { DocumentVersion } from "../types"; // 版本的格式

/** 上傳新版本（sd-api-201）。 */
export function uploadVersion(form: FormData): Promise<void> {
  return postForm<void>("/edit/documents/versions/upload", form); // 含檔案，因此使用表單
}

/** 查詢版本清單（sd-api-202）。 */
export function getVersions(documentId: string): Promise<DocumentVersion[]> {
  return getData<DocumentVersion[]>("/edit/documents/versions/query", { documentId }); // 以文件識別碼查詢
}

/** 下載指定的歷史版本（sd-api-203）。 */
export function downloadVersion(documentId: string, versionNumber: number): Promise<Blob> {
  return getBlob("/edit/documents/versions/download/history", { documentId, versionNumber }); // 取得檔案內容
}

/** 刪除指定的版本（sd-api-204）；後端須依 versionNumber 只刪除該版本，不可刪除整份文件。 */
export function deleteVersion(documentId: string, versionNumber: number): Promise<void> {
  return postData<void>("/edit/documents/versions/delete", { documentId, versionNumber }); // POST 送出 JSON
}
