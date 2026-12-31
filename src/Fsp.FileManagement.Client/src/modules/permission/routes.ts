// ============================================================================
// 檔案：src/modules/permission/routes.ts
// 用途：設定測試身分頁的網址（人員四）。只在開發環境載入，正式建置時不會出現。
// 說明：只有開發模式才會產生這個頁面
// 使用：router/index.ts
// 注意：不可移除開發環境的判斷
// ============================================================================

import type { RouteRecordRaw } from "vue-router"; // 頁面設定的型別

/** 開發時才需要的頁面。 */
const devRoutes: RouteRecordRaw[] = [
  {
    path: "/dev-identity", // 網址
    component: () => import("./pages/DevIdentityPage.vue"), // 開啟頁面時才載入程式
    meta: { title: "測試身分", order: 90 }, // 不設定功能編號，任何測試帳號都能切換回來
  },
];

export default import.meta.env.DEV ? devRoutes : []; // 正式環境回傳空清單
