// ============================================================================
// 檔案：src/constants/alertMessages.ts
// 用途：集中管理錯誤訊息的文字，把後端的錯誤代碼轉成使用者看得懂的中文。
// 說明：依錯誤代碼對應文字；沒有對應時使用後端提供的訊息
// 使用：toResult.ts
// 注意：後端 ErrorCodes.cs 新增代碼時要一起新增
// ============================================================================

import { ApiError } from "@/api/apiError"; // API 失敗時的統一錯誤

/** 訊息的種類，會決定顯示的顏色與圖示。 */
export type AlertType = "success" | "info" | "warning" | "error";

/** 畫面使用的錯誤格式。 */
export interface ViewError {
  type: AlertType; // 訊息種類
  text: string; // 顯示的文字
}

/** 後端錯誤代碼對應的文字；代碼須與後端 ErrorCodes.cs 一致。 */
const messages: Record<string, string> = {
  VALIDATION_ERROR: "輸入資料有誤，請修正後再送出。", // 400
  UNAUTHENTICATED: "尚未登入或登入已失效。", // 401
  FORBIDDEN: "您沒有執行此操作的權限。", // 403
  NOT_FOUND: "找不到指定的資料，可能已被刪除。", // 404
  NOT_IMPLEMENTED: "此功能尚未開放。", // 501，後端尚未完成
};

/** 把錯誤轉成畫面訊息。 */
export function toViewError(error: unknown): ViewError {
  // 不是 API 的錯誤，通常是前端程式本身的問題。
  if (!(error instanceof ApiError)) {
    return { type: "error", text: "發生未預期的錯誤，請稍後再試。" }; // 不顯示技術細節
  }

  const fieldText = Object.values(error.fieldErrors).flat().join("；"); // 把各欄位的錯誤合併成一段文字
  const text = fieldText || messages[error.errorCode] || getStatusText(error.status); // 越明確的訊息越優先
  const trace = error.status >= 500 && error.traceId ? `（追蹤碼：${error.traceId}）` : ""; // 系統錯誤才附上追蹤碼
  const isWarning = error.status === 409 || error.status === 429; // 這兩種情況重試就可能成功
  return { type: isWarning ? "warning" : "error", text: text + trace }; // 組成畫面訊息
}

/** 沒有錯誤代碼時，依 HTTP 狀態碼決定文字。 */
function getStatusText(status: number): string {
  if (status === 0) return "無法確認連線結果，請檢查網路後再確認資料狀態。"; // 沒有收到回應
  if (status === 409) return "資料已被異動，請重新載入後再試。"; // 其他人同時修改
  if (status === 413) return "檔案超過大小上限。"; // 請求內容太大
  if (status === 429) return "操作過於頻繁，請稍後再試。"; // 短時間內送出太多次
  if (status >= 500) return "服務暫時無法使用，請稍後再試。"; // 後端發生錯誤
  return "操作失敗，請稍後再試。"; // 其他情況
}
