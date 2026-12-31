// ============================================================================
// 檔案：src/modules/documents/services/editService.ts
// 用途：版本與刪除的前端邏輯（人員二），包含組成表單、整理日期與處理結果。
// 說明：位於畫面與 API 之間，負責準備資料與整理結果
// 使用：VersionDialog.vue
// 注意：不可在這裡操作畫面，例如開啟通知
// ============================================================================

import { toResult } from "@/api/toResult"; // 統一處理成功與失敗
import type { Result } from "@/types/result"; // 成功或失敗的統一格式
import { formatDateTime } from "@/utils/dateUtils"; // 日期顯示
import * as editApi from "../api/editApi"; // 版本 API
import type { DocumentVersion } from "../types"; // 版本的格式

/** 載入版本清單，並把時間轉成畫面格式。 */
export function loadVersions(documentId: string): Promise<Result<DocumentVersion[]>> {
  return toResult(async () => { // 包起來執行，失敗時自動轉成錯誤訊息
    const versions = await editApi.getVersions(documentId); // 查詢所有版本
    return versions.map((version) => ({ ...version, createdAt: formatDateTime(version.createdAt) })); // 只改時間，其他欄位不變
  });
}

/** 上傳新版本。 */
export function uploadVersion(documentId: string, file: File): Promise<Result<void>> {
  const form = new FormData(); // 含檔案的請求要使用 FormData
  form.append("DocumentId", documentId); // 名稱須與後端 UploadVersionRequest 的屬性一致
  form.append("File", file); // 新版本的檔案
  return toResult(() => editApi.uploadVersion(form)); // 呼叫 API 並統一處理結果
}

/** 取得歷史版本的檔案內容。 */
export function downloadVersion(documentId: string, versionNumber: number): Promise<Result<Blob>> {
  return toResult(() => editApi.downloadVersion(documentId, versionNumber)); // 呼叫 API 並統一處理結果
}

/** 刪除指定的版本。 */
export function deleteVersion(documentId: string, versionNumber: number): Promise<Result<void>> {
  return toResult(() => editApi.deleteVersion(documentId, versionNumber)); // 呼叫 API 並統一處理結果
}
