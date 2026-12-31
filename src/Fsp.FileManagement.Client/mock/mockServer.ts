// ============================================================================
// 檔案：mock/mockServer.ts
// 用途：把模擬後端接到 Vite 開發伺服器。執行 npm run dev:mock 時使用；資料與規則寫在 mockApi.ts。
// 說明：攔截 /api 開頭的請求，改由 mockApi.ts 回應
// 使用：npm run dev:mock
// 注意：npm run dev 與正式建置都不會使用
// ============================================================================

import type { IncomingMessage, ServerResponse } from "node:http"; // Node.js 的請求與回應型別
import type { Plugin } from "vite"; // Vite 擴充功能的型別
import { handleMockRequest } from "./mockApi"; // 模擬後端的資料與規則

/** 讀取完整的請求內容。 */
async function readBody(request: IncomingMessage): Promise<Response> {
  const chunks: BlobPart[] = []; // 存放分段收到的內容
  for await (const chunk of request) chunks.push(chunk as BlobPart); // 依序接收
  return new Response(new Blob(chunks), { headers: { "content-type": request.headers["content-type"] ?? "" } }); // 保留內容類型才能正確解析
}

/** 處理所有 /api 開頭的請求；其他請求交給 Vite。 */
export async function mockMiddleware(request: IncomingMessage, response: ServerResponse, next: () => void): Promise<void> {
  const url = new URL(request.url ?? "/", "http://localhost"); // 解析網址
  if (!url.pathname.startsWith("/api/")) return next(); // 不是 API，交給 Vite 處理

  // 切換測試帳號：把帳號記在 Cookie，再回到首頁。
  if (url.pathname.startsWith("/api/dev/login/")) {
    const newUserId = url.pathname.split("/").pop() ?? ""; // 網址最後一段是帳號
    response.writeHead(302, { "Set-Cookie": `mock-user=${newUserId}; Path=/; HttpOnly; SameSite=Lax`, Location: "/" }); // 302 代表轉到其他網址
    response.end(); // 結束回應
    return; // 不再往下
  }

  const userId = /mock-user=(\w+)/.exec(request.headers.cookie ?? "")?.[1]; // 從 Cookie 取得帳號
  const result = await handleMockRequest({ method: request.method ?? "GET", url, userId, body: await readBody(request) }); // 執行模擬後端
  response.statusCode = result.status; // 狀態碼
  response.setHeader("Content-Type", result.contentType); // 內容類型
  response.end(result.body); // 送出內容
}

/** 提供給 vite.config.ts 使用的擴充功能。 */
export function mockServer(): Plugin {
  return { // 擴充功能的內容
    name: "mock-server", // 擴充功能名稱
    // 開發伺服器啟動時執行。
    configureServer(server) {
      server.config.logger.info("\n  目前使用模擬資料，不會連到後端\n"); // 提醒目前的模式
      server.middlewares.use((request, response, next) => void mockMiddleware(request, response, next)); // 攔截 API 請求
    },
  };
}
