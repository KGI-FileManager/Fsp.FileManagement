// ============================================================================
// 檔案：src/modules/documents/types.ts
// 用途：文件管理中心使用的所有資料格式。
// 　　　標示「暫定」的格式，後端 API 尚未完成；完成後請依後端的 Response 類別修正欄位名稱。
// 說明：依負責人分區，方便各自修改
// 使用：documents 模組的所有檔案
// 注意：共用檔案，修改前先告知其他人
// ============================================================================

// ===== 人員一：上傳 =====

/** 上傳規則，對應後端 UploadRulesResponse.cs。 */
export interface UploadRules {
  allowedExtensions: string[]; // 可以上傳的副檔名，例如 .pdf
  maxFileSizeBytes: number; // 單檔大小上限（位元組）
  maxTotalSizeBytes: number; // 單批總容量上限（位元組）
  maxFileCount: number; // 單批檔案數上限
}

/** 上傳表單的內容，對應後端 UploadDocumentsRequest.cs。 */
export interface UploadForm {
  businessType: string | null; // 業務種類；尚未選擇時為 null
  businessNumber: string; // 業務流水號
  files: File[]; // 選取的檔案
}

// ===== 人員二：版本 =====

/** 文件的一個版本（暫定）。 */
export interface DocumentVersion {
  versionNumber: number; // 版本號
  originalName: string; // 原始檔名
  createdByName: string; // 上傳的人
  createdAt: string; // 上傳時間
}

// ===== 人員三：查詢與分享 =====

/** 畫面上的查詢條件。 */
export interface DocumentFilters {
  name: string; // 文件名稱關鍵字
  businessType: string | null; // 業務種類；清除選項時為 null
  businessNumber: string; // 業務流水號
  createdFrom: string; // 建立日期起日，例如 2026-12-01
  createdTo: string; // 建立日期迄日
}

/** 送到後端的查詢條件，對應後端 SearchDocumentsRequest.cs；沒有填寫的條件不送出。 */
export interface SearchDocumentsQuery {
  name?: string; // 文件名稱關鍵字
  businessType?: string; // 業務種類
  businessNumber?: string; // 業務流水號
  createdFrom?: string; // 建立日期起日
  createdTo?: string; // 建立日期迄日
  pageNumber: number; // 頁碼，從 1 開始
  pageSize: number; // 每頁筆數
}

/** 清單中的一份文件（暫定）。 */
export interface DocumentItem {
  documentId: string; // 文件識別碼
  name: string; // 文件名稱，包含副檔名
  businessType: string; // 業務種類
  businessNumber: string; // 業務流水號
  currentVersion: number; // 目前版本號
  departmentName: string; // 所屬部門
  createdByName: string; // 建立的人
  createdAt: string; // 建立時間
}

/** 一頁的查詢結果（暫定）。 */
export interface DocumentPage {
  items: DocumentItem[]; // 這一頁的文件
  totalCount: number; // 符合條件的總筆數
}

/** 清單每一列可以執行的操作。 */
export type DocumentAction = "preview" | "download" | "version" | "share";

/** 建立分享的內容，對應後端 CreateShareRequest.cs。 */
export interface CreateShareRequest {
  documentId: string; // 文件識別碼
  groupNumber: string; // 分享對象的群組編號
  canPreview: boolean; // 是否可以預覽
  canDownload: boolean; // 是否可以下載
  expiresAt: string | null; // 到期時間；null 代表不限期
}

/** 一筆分享紀錄（暫定）。 */
export interface ShareRecord {
  shareId: string; // 分享紀錄識別碼
  groupNumber: string; // 群組編號
  groupName: string; // 群組名稱
  canPreview: boolean; // 是否可以預覽
  canDownload: boolean; // 是否可以下載
  expiresAt: string | null; // 到期時間；null 代表不限期
}
