// ============================================================================
// 檔案：src/modules/documents/routes.ts
// 用途：設定文件管理中心的網址與權限，router/index.ts 會自動讀取。
// 說明：meta 內設定標題與需要的功能編號，選單會自動讀取
// 使用：router/index.ts
// 注意：功能編號一律使用 functionIds，不可直接寫數字
// ============================================================================

import type { RouteRecordRaw } from "vue-router"; // 頁面設定的型別
import { functionIds } from "@/constants/functionIds"; // 功能編號

export default [ // 這個模組的頁面清單
  {
    path: "/documents", // 網址
    component: () => import("./pages/DocumentsPage.vue"), // 開啟頁面時才載入程式，首頁會比較快
    meta: { title: "文件管理中心", functionId: functionIds.documentListPage, order: 10 }, // 選單名稱、權限與順序
  },
] satisfies RouteRecordRaw[]; // 檢查設定是否符合格式
