// ============================================================================
// 檔案：src/types/router.d.ts
// 用途：告訴 TypeScript，每個頁面可以附加哪些資訊（routes.ts 裡的 meta）。
// 說明：包含頁面標題與功能編號
// 使用：各模組的 routes.ts
// 注意：只有型別，不會產生任何程式
// ============================================================================

import "vue-router"; // 載入原本的型別，才能在下面擴充

declare module "vue-router" { // 擴充 vue-router 的型別
  interface RouteMeta { // 頁面可以附加的資訊
    title?: string; // 上方選單顯示的名稱
    functionId?: number; // 可以看到這個頁面的功能編號；沒有設定代表不限制
    order?: number; // 選單排列順序，數字小的在前面
  }
}

export {}; // 讓 TypeScript 把這個檔案當成模組
