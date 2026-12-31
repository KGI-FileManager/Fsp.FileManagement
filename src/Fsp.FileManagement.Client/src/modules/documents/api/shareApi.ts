// ============================================================================
// 檔案：src/modules/documents/api/shareApi.ts
// 用途：查詢、預覽、下載與分享相關的 API 路徑（人員三）。只負責呼叫，不處理畫面與錯誤訊息。
// 說明：一個方法對應一支 API
// 使用：shareService.ts
// 注意：路徑須與後端 ShareController.cs 一致
// ============================================================================

import { getBlob, getData, postData } from "@/api/client"; // 共用的 API 呼叫方法
import type { CreateShareRequest, DocumentPage, SearchDocumentsQuery, ShareRecord } from "../types"; // 資料格式

/** 查詢文件清單（sd-api-301）。 */
export function searchDocuments(query: SearchDocumentsQuery): Promise<DocumentPage> {
  return getData<DocumentPage>("/share/documents", query); // 後端只會回傳有權限的文件
}

/** 預覽目前版本（sd-api-302）。 */
export function previewDocument(documentId: string): Promise<Blob> {
  return getBlob("/share/documents/preview", { documentId }); // 取得檔案內容
}

/** 下載目前版本（sd-api-303）。 */
export function downloadDocument(documentId: string): Promise<Blob> {
  return getBlob("/share/documents/download", { documentId }); // 取得檔案內容
}

/** 分享給群組（sd-api-304）。 */
export function createShare(request: CreateShareRequest): Promise<void> {
  return postData<void>("/share/documents/shares/settings", request); // POST 送出 JSON
}

/** 查詢分享紀錄（sd-api-305）。 */
export function getShareHistory(documentId: string): Promise<ShareRecord[]> {
  return getData<ShareRecord[]>("/share/documents/shares/history", { documentId }); // 以文件識別碼查詢
}

/** 撤銷分享（sd-api-306）。 */
export function revokeShare(shareId: string): Promise<void> {
  return postData<void>("/share/delete", { shareId }); // 以分享紀錄識別碼撤銷
}
