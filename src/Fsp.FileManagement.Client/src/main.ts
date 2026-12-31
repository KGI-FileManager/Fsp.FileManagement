// ============================================================================
// 檔案：src/main.ts
// 用途：前端程式的起點。載入樣式與套件，再把畫面放進 index.html。
// 說明：依序載入樣式、狀態管理、路由與 Vuetify
// 使用：index.html
// 注意：新增全站套件時才需要修改
// ============================================================================

import "@mdi/font/css/materialdesignicons.css"; // 圖示字型
import "vuetify/styles"; // Vuetify 的樣式
import { createPinia } from "pinia"; // 全站共用狀態的工具
import { createApp } from "vue"; // 建立 Vue 應用程式
import AppLayout from "@/layouts/AppLayout.vue"; // 最外層的畫面
import vuetify from "@/plugins/vuetify"; // 企業配色與元件設定
import { router } from "@/router"; // 網址與頁面的對應

createApp(AppLayout) // 以 AppLayout 作為最外層畫面
  .use(createPinia()) // 啟用共用狀態
  .use(router) // 啟用換頁功能
  .use(vuetify) // 啟用 Vuetify 元件
  .mount("#app"); // 放進 index.html 的 <div id="app">
