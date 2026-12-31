// ============================================================================
// 檔案：src/modules/documents/services/shareService.ts
// 用途：查詢、預覽、下載與分享的前端邏輯（人員三），包含整理查詢條件、日期與處理結果。
// 說明：位於畫面與 API 之間，負責準備資料與整理結果
// 使用：DocumentsPage、PreviewDialog 與 ShareDialog
// 注意：不可在這裡操作畫面，例如開啟通知
// ============================================================================

import { toResult } from "@/api/toResult"; // 統一處理成功與失敗
import type { Result } from "@/types/result"; // 成功或失敗的統一格式
import { formatDateTime } from "@/utils/dateUtils"; // 日期顯示
import * as shareApi from "../api/shareApi"; // 查詢與分享 API
import type { CreateShareRequest, DocumentFilters, DocumentPage, ShareRecord } from "../types"; // 資料格式

/** 每頁顯示的筆數。 */
export const PAGE_SIZE = 20;

/** 建立空白的查詢條件；每次都產生新的物件，避免不同地方改到同一份。 */
export function createEmptyFilters(): DocumentFilters {
  return { name: "", businessType: null, businessNumber: "", createdFrom: "", createdTo: "" }; // 全部不限制
}

/** 查詢文件清單。 */
export function searchDocuments(filters: DocumentFilters, pageNumber: number): Promise<Result<DocumentPage>> {
  return toResult(async () => { // 包起來執行，失敗時自動轉成錯誤訊息
    const page = await shareApi.searchDocuments({ // 呼叫 API
      name: filters.name.trim() || undefined, // 空白時改為 undefined，Axios 就不會送出這個條件
      businessType: filters.businessType || undefined, // 沒有選擇時不送出
      businessNumber: filters.businessNumber.trim() || undefined, // 空白時不送出
      createdFrom: filters.createdFrom || undefined, // 沒有填寫時不送出
      createdTo: filters.createdTo || undefined, // 沒有填寫時不送出
      pageNumber, // 要查詢第幾頁
      pageSize: PAGE_SIZE, // 每頁筆數
    });
    // 把時間轉成畫面格式，其他欄位不變。
    return { ...page, items: page.items.map((item) => ({ ...item, createdAt: formatDateTime(item.createdAt) })) };
  });
}

/** 取得預覽用的檔案內容。 */
export function previewDocument(documentId: string): Promise<Result<Blob>> {
  return toResult(() => shareApi.previewDocument(documentId)); // 呼叫 API 並統一處理結果
}

/** 取得下載用的檔案內容。 */
export function downloadDocument(documentId: string): Promise<Result<Blob>> {
  return toResult(() => shareApi.downloadDocument(documentId)); // 呼叫 API 並統一處理結果
}

/** 分享給群組；expireDate 為空字串代表不限期。 */
export function createShare(
  request: Omit<CreateShareRequest, "expiresAt">, // 除了到期時間以外的內容
  expireDate: string, // 畫面選擇的日期，例如 2026-12-31
): Promise<Result<void>> { // 只回傳成功或失敗，沒有資料
  const expiresAt = expireDate ? `${expireDate}T23:59:59` : null; // 選擇的日期當天仍然有效
  return toResult(() => shareApi.createShare({ ...request, expiresAt })); // 呼叫 API 並統一處理結果
}

/** 載入分享紀錄，並把到期時間轉成畫面格式。 */
export function loadShareHistory(documentId: string): Promise<Result<ShareRecord[]>> {
  return toResult(async () => { // 包起來執行，失敗時自動轉成錯誤訊息
    const records = await shareApi.getShareHistory(documentId); // 查詢分享紀錄
    return records.map((record) => ({ // 逐筆整理
      ...record, // 其他欄位不變
      expiresAt: record.expiresAt && formatDateTime(record.expiresAt), // 不限期時維持 null
    }));
  });
}

/** 撤銷分享。 */
export function revokeShare(shareId: string): Promise<Result<void>> {
  return toResult(() => shareApi.revokeShare(shareId)); // 呼叫 API 並統一處理結果
}
