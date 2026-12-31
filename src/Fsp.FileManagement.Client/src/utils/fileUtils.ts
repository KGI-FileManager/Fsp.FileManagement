// ============================================================================
// 檔案：src/utils/fileUtils.ts
// 用途：處理檔案的共用小工具，不包含任何業務規則。
// 說明：包含取得副檔名、顯示檔案大小與存成檔案
// 使用：上傳、預覽與下載功能
// 注意：上傳限制等規則寫在 uploadService.ts
// ============================================================================

/** 取得小寫的副檔名，例如 A.PDF 會得到 .pdf。 */
export function getExtension(fileName: string): string {
  const dot = fileName.lastIndexOf("."); // 找到最後一個句點
  return dot < 0 ? "" : fileName.slice(dot).toLowerCase(); // 沒有句點就沒有副檔名
}

/** 把位元組換算成容易閱讀的大小。 */
export function formatFileSize(bytes: number): string {
  if (bytes >= 1024 * 1024) return `${(bytes / 1024 / 1024).toFixed(1)} MB`; // 1 MB 以上
  return `${Math.max(1, Math.round(bytes / 1024))} KB`; // 未滿 1 KB 也顯示 1 KB
}

/** 讓瀏覽器把檔案內容存成檔案。 */
export function saveFile(content: Blob, fileName: string): void {
  const url = URL.createObjectURL(content); // 為檔案內容建立暫時的網址
  const link = document.createElement("a"); // 建立一個看不見的連結
  link.href = url; // 連結指向檔案內容
  link.download = fileName; // 指定下載後的檔名
  link.click(); // 模擬使用者點擊連結
  setTimeout(() => URL.revokeObjectURL(url), 1000); // 稍後釋放記憶體，避免下載還沒開始就失效
}
