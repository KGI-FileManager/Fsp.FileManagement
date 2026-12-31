// ============================================================================
// 檔案：src/router/index.ts
// 用途：設定網址與頁面的對應。會自動收集各模組的 routes.ts，新增頁面時不需要修改這個檔案。
// 說明：以檔名規則尋找所有 modules 底下的 routes.ts
// 使用：main.ts
// 注意：只要依規則建立 routes.ts，網址就會自動加入
// ============================================================================

import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router"; // 換頁功能

// 找出所有模組的 routes.ts；eager 代表立即載入。
const modules = import.meta.glob<{ default: RouteRecordRaw[] }>("../modules/*/routes.ts", { eager: true });

/** 所有頁面，同時也是上方選單的來源。 */
export const pageRoutes = Object.values(modules)
  .flatMap((module) => module.default) // 把各模組的頁面合併成一個清單
  .sort((a, b) => (a.meta?.order ?? 0) - (b.meta?.order ?? 0)); // 依 order 由小到大排列

export const router = createRouter({ // 建立換頁功能
  history: createWebHistory(), // 使用一般網址，不會出現 #
  routes: [ // 網址清單
    ...pageRoutes, // 各模組的頁面
    { path: "/:pathMatch(.*)*", redirect: "/documents" }, // 首頁或不存在的網址，都導向文件管理中心
  ],
});
