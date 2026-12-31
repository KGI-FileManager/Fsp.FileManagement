// ============================================================================
// 檔案：playwright.config.ts
// 用途：設定 Playwright（自動操作瀏覽器的測試工具）。執行 npm run test 時會使用。
// 說明：指定測試檔位置、測試網址，以及如何啟動網站
// 使用：npm run test
// 注意：第一次執行前，要先執行 npx playwright install chromium
// ============================================================================

import { defineConfig } from "@playwright/test"; // 提供設定檔的型別提示

export default defineConfig({ // 匯出設定
  testDir: "tests/e2e", // 測試檔放在這個資料夾
  use: { baseURL: "http://localhost:5173" }, // 測試中的 /documents 會自動補上這個網址
  webServer: { // 測試時使用的網站
    command: "npm run dev", // 測試前先啟動前端
    url: "http://localhost:5173", // 這個網址有回應後才開始測試
    reuseExistingServer: !process.env.CI, // 本機已啟動前端時直接沿用；自動檢查環境則一律重新啟動
  },
});
