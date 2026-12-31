// ============================================================================
// 檔案：src/api/apiError.ts
// 用途：把 Axios 的錯誤整理成固定格式，其他程式不需要認識 Axios。
// 說明：把 HTTP 狀態碼、錯誤代碼與欄位錯誤整理成 ApiError
// 使用：client.ts 與 alertMessages.ts
// 注意：頁面不可直接解讀 HTTP 狀態碼
// ============================================================================

import { isAxiosError } from "axios"; // 判斷是不是 Axios 產生的錯誤
import type { ApiResponse } from "./types"; // 後端的回應格式

/** API 失敗時使用的統一錯誤；只存放資料，不決定畫面文字。 */
export class ApiError extends Error {
  constructor( // 建立錯誤時要提供的資料
    readonly status: number, // HTTP 狀態碼；沒有收到回應時為 0
    readonly errorCode: string, // 後端的錯誤代碼
    readonly fieldErrors: Record<string, string[]>, // 各欄位的錯誤
    readonly traceId: string, // 追蹤碼
  ) {
    super(errorCode || `HTTP ${status}`); // 設定錯誤名稱，方便在開發者工具查看
  }
}

/** 把任何錯誤轉成 ApiError。 */
export async function toApiError(error: unknown): Promise<ApiError> {
  // 不是 Axios 錯誤或沒有收到回應，例如斷線、逾時。
  if (!isAxiosError(error) || !error.response) {
    return new ApiError(0, "", {}, ""); // 狀態碼 0 代表不確定後端有沒有處理
  }

  const body = await readBody(error.response.data); // 讀取後端回傳的錯誤內容
  return new ApiError( // 組成統一錯誤
    error.response.status, // HTTP 狀態碼
    body?.errorCode ?? "", // 沒有錯誤代碼時使用空字串
    body?.fieldErrors ?? {}, // 沒有欄位錯誤時使用空物件
    body?.traceId ?? "", // 沒有追蹤碼時使用空字串
  );
}

/** 讀取錯誤內容；下載檔案失敗時，內容會包在 Blob 裡，要先還原成 JSON。 */
async function readBody(data: unknown): Promise<Partial<ApiResponse<unknown>> | null> {
  // 下載類 API 的錯誤內容是 Blob。
  if (data instanceof Blob) {
    try { // 嘗試執行，失敗時會跳到 catch
      return JSON.parse(await data.text()); // 先轉成文字，再轉成物件
    } catch { // 執行失敗
      return null; // 內容不是 JSON，例如 Nginx 的錯誤頁
    }
  }
  return typeof data === "object" ? data : null; // 一般 API 已經是物件，直接使用
}
