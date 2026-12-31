// ============================================================================
// 檔案：src/api/toResult.ts
// 用途：讓 service 用同一種方式處理成功與失敗，不必在每個方法重複寫 try / catch。
// 說明：成功時回傳資料，失敗時回傳可以直接顯示的訊息
// 使用：各模組的 service
// 注意：新增 service 方法時，一律使用這個方法包起來
// ============================================================================

import { toViewError } from "@/constants/alertMessages"; // 把錯誤轉成畫面文字
import type { Result } from "@/types/result"; // 成功或失敗的統一格式

/** 執行 API；成功時回傳資料，失敗時回傳可以直接顯示的訊息。 */
export async function toResult<T>(task: () => Promise<T>): Promise<Result<T>> {
  try { // 嘗試執行，失敗時會跳到 catch
    return { ok: true, data: await task() }; // 成功
  } catch (error) { // 執行失敗，error 是失敗原因
    return { ok: false, error: toViewError(error) }; // 失敗
  }
}
