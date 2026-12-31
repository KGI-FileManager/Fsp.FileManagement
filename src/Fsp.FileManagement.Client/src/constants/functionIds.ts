// ============================================================================
// 檔案：src/constants/functionIds.ts
// 用途：集中管理功能編號。畫面用這些編號決定要不要顯示頁面與按鈕。
// 　　　編號須與後端 Common/Security/FunctionIds.cs 及 functions_Seed.sql 一致。
// 　　　按鈕直接使用對應 API 的編號，因此看得到按鈕的人就一定能呼叫該 API。
// 說明：以名稱代替數字，避免在畫面中直接寫 3101 這類編號
// 使用：session.can() 與 routes.ts
// 注意：隱藏按鈕只是畫面效果，真正的檢查在後端
// ============================================================================

export const functionIds = { // 所有功能編號
  documentListPage: 3010, // 頁面：文件管理中心

  uploadDocuments: 3101, // 人員一：多檔上傳

  uploadVersion: 3201, // 人員二：上傳新版本
  getVersions: 3202, // 人員二：查詢版本清單
  downloadHistoryVersion: 3203, // 人員二：下載歷史版本
  deleteVersion: 3204, // 人員二：刪除指定版本

  previewDocument: 3302, // 人員三：預覽
  downloadDocument: 3303, // 人員三：下載
  createShare: 3304, // 人員三：建立分享
  getShareHistory: 3305, // 人員三：查詢分享紀錄
  revokeShare: 3306, // 人員三：撤銷分享
} as const; // as const 代表這些值不可修改
