// ============================================================================
// 檔案：src/api/client.ts
// 用途：全站唯一的 Axios 設定，所有 API 都由這裡送出。頁面不可直接使用，須經過 service 與 api。
// 說明：設定 API 網址、逾時、Cookie 與共用標頭，並提供 getData、postData、postForm、getBlob
// 使用：各模組的 api 檔案
// 注意：這裡會影響所有 API，修改前先通知全組
// ============================================================================

import axios from "axios"; // 呼叫 API 的套件
import { toApiError } from "./apiError"; // 統一錯誤格式
import type { ApiResponse } from "./types"; // 後端的回應格式

/** 上傳與下載檔案的等待時間：10 分鐘（單位為毫秒）。 */
const FILE_TIMEOUT = 10 * 60_000;

/** 全站共用的 Axios。 */
const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "/api", // API 的開頭路徑，設定在 .env
  timeout: 30_000, // 一般 API 最多等 30 秒
});

// 每次送出請求前執行。
apiClient.interceptors.request.use((config) => {
  config.headers.set("X-Trace-Id", createId()); // 加上追蹤碼，前後端可以對應同一次請求
  return config; // 繼續送出請求
});

// 每次收到回應後執行。
apiClient.interceptors.response.use(
  (response) => response, // 成功時不處理，直接往下傳
  async (error: unknown) => Promise.reject(await toApiError(error)), // 失敗時先轉成統一格式再往外丟
);

/** 產生不重複的識別碼；randomUUID 在非 HTTPS 環境不能使用，因此改用 getRandomValues。 */
export function createId(): string {
  const bytes = crypto.getRandomValues(new Uint8Array(16)); // 產生 16 個隨機位元組
  return Array.from(bytes, (value) => value.toString(16).padStart(2, "0")).join(""); // 轉成 32 個英數字
}

/** 以 GET 查詢資料，只回傳 data 的部分。 */
export async function getData<T>(url: string, params?: object): Promise<T> {
  const response = await apiClient.get<ApiResponse<T>>(url, { params }); // params 會變成網址後面的 ?名稱=值
  return response.data.data; // 第一個 data 是 Axios 的，第二個 data 是後端格式的
}

/** 以 POST 送出 JSON 資料，只回傳 data 的部分。 */
export async function postData<T>(url: string, body: object): Promise<T> {
  const response = await apiClient.post<ApiResponse<T>>(url, body); // body 會自動轉成 JSON
  return response.data.data; // 只取出實際資料
}

/** 以 POST 送出含檔案的表單。 */
export async function postForm<T>(url: string, form: FormData, headers?: Record<string, string>): Promise<T> {
  const response = await apiClient.post<ApiResponse<T>>(url, form, { headers, timeout: FILE_TIMEOUT }); // 大檔案需要較長時間
  return response.data.data; // 只取出實際資料
}

/** 以 GET 取得檔案內容。 */
export async function getBlob(url: string, params: object): Promise<Blob> {
  const response = await apiClient.get<Blob>(url, { params, responseType: "blob", timeout: FILE_TIMEOUT }); // blob 代表檔案內容
  return response.data; // 檔案不使用統一回應格式，直接回傳
}
