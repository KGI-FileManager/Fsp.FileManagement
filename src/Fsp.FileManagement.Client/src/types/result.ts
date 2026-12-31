// ============================================================================
// 檔案：src/types/result.ts
// 用途：定義 service 回傳給頁面的格式。頁面只看 ok，不需要認識 HTTP 狀態碼。
// 說明：成功時有 data，失敗時有 error，TypeScript 會提醒要先檢查 ok
// 使用：toResult.ts、service 與頁面
// 注意：一般不需要修改
// ============================================================================

import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式

/** ok 為 true 時有 data；為 false 時有 error。 */
export type Result<T> = { ok: true; data: T } | { ok: false; error: ViewError };
