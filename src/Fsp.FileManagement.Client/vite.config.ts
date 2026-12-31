// ============================================================================
// 檔案：vite.config.ts
// 用途：設定 Vite（開發伺服器與建置工具），包含網址、路徑縮寫、API 轉送與模擬模式。
// 說明：開發時把 /api 轉送到後端的 5090，模擬模式則改用 mock
// 使用：npm run dev、dev:mock 與 build
// 注意：後端連接埠改變時，要修改轉送位置
// ============================================================================

import { fileURLToPath, URL } from "node:url"; // Node.js 內建工具，用來計算資料夾的實際位置
import vue from "@vitejs/plugin-vue"; // 讓 Vite 看得懂 .vue 檔
import { defineConfig } from "vite"; // 提供設定檔的型別提示
import { mockServer } from "./mock/mockServer"; // 模擬後端

export default defineConfig(({ command, mode }) => { // command 是 serve 或 build；mode 是執行模式
  const useMock = command === "serve" && mode === "mock"; // 只有執行 npm run dev:mock 時才使用模擬資料

  return { // 回傳設定
    plugins: useMock ? [vue(), mockServer()] : [vue()], // 模擬模式多啟用模擬後端
    resolve: { // 尋找檔案的方式
      // 讓 @/ 代表 src/，須與 tsconfig.json 的 paths 一致。
      alias: { "@": fileURLToPath(new URL("./src", import.meta.url)) },
    },
    server: { // 開發伺服器
      port: 5173, // 開發網址固定為 http://localhost:5173
      strictPort: true, // 5173 被占用時直接報錯，不要自動換成別的埠號
      // 將 /api 轉送到後端；瀏覽器只看到同一個網址，因此後端不需設定 CORS。模擬模式不轉送。
      proxy: useMock ? undefined : { "/api": "http://localhost:5090" },
    },
  };
});
