// ============================================================================
// 檔案：tests/e2e/mockApi.ts
// 用途：測試用的假後端。測試時不需要啟動真正的後端，由這裡回傳固定資料。
// 說明：攔截瀏覽器送出的 API，並記錄送出的內容供測試檢查
// 使用：documents.spec.ts
// 注意：與 mock 資料夾用途不同：這裡的資料固定，只用於自動測試
// ============================================================================

import type { Page, Route } from "@playwright/test"; // Playwright 的型別

/** 測試用的文件。 */
export const sampleDocument = {
  documentId: "doc-001", // 文件識別碼
  name: "掛失申請書.pdf", // 文件名稱
  businessType: "股票掛失", // 業務種類
  businessNumber: "A-001", // 業務流水號
  currentVersion: 2, // 目前版本
  departmentName: "測試甲部", // 所屬部門
  createdByName: "測試經辦", // 建立人
  createdAt: "2026-12-28T15:20:00", // 建立時間
};

/** 組成後端的成功格式。 */
function ok(data: unknown): object {
  return { success: true, errorCode: "", message: "", data, fieldErrors: null, traceId: "t1" }; // 與 ApiResponse 相同
}

/** 回傳成功結果。 */
export function reply(route: Route, data: unknown): Promise<void> {
  return route.fulfill({ json: ok(data) }); // 狀態碼預設為 200
}

/** 回傳失敗結果。 */
export function fail(route: Route, status: number, errorCode: string): Promise<void> {
  return route.fulfill({ status, json: { ...(ok(null) as object), success: false, errorCode } }); // 指定狀態碼與錯誤代碼
}

/** 準備登入身分與文件清單；ids 是這個人可以使用的功能編號。 */
export async function mockBase(page: Page, ids: number[]): Promise<void> {
  // 先攔截所有 API，避免測試不小心連到真正的後端。
  await page.route("**/api/**", (route) => fail(route, 501, "NOT_IMPLEMENTED"));
  // 登入身分；後註冊的攔截會優先使用。
  await page.route("**/api/me", (route) =>
    reply(route, { // 回傳登入身分
      userId: "staff01", // 員工代號
      userName: "測試經辦", // 員工姓名
      departmentId: "DEPT_A", // 部門代號
      departmentName: "測試甲部", // 部門名稱
      groups: [], // 所屬群組
      functionIds: ids, // 可用功能
    }),
  );
  // 文件清單；結尾的 * 代表後面可以有查詢條件。
  await page.route("**/api/share/documents?*", (route) => reply(route, { items: [sampleDocument], totalCount: 1 }));
}
