// ============================================================================
// 檔案：tests/e2e/documents.spec.ts
// 用途：文件管理中心的自動測試。模擬使用者操作，確認畫面與送出的內容正確。
// 說明：依經辦與主管等不同權限，操作查詢、上傳、版本與分享
// 使用：npm run test
// 注意：修改畫面文字時，測試中尋找的文字也要一起修改
// ============================================================================

import { expect, test } from "@playwright/test"; // 測試工具
import { functionIds } from "../../src/constants/functionIds"; // 功能編號
import { fail, mockBase, reply, sampleDocument } from "./mockApi"; // 假後端

const allIds = Object.values(functionIds); // 擁有所有功能的人

/** 測試用的上傳規則。 */
const rules = { allowedExtensions: [".pdf"], maxFileSizeBytes: 1024, maxTotalSizeBytes: 1500, maxFileCount: 2 };

/** 建立測試用的檔案。 */
function createFile(name: string, size: number) {
  return { name, mimeType: "application/pdf", buffer: Buffer.alloc(size, "a") }; // 內容不重要，只需要大小正確
}

test("TC-001 顯示文件清單", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.goto("/"); // 首頁會導向文件管理中心
  await expect(page).toHaveURL(/\/documents$/); // 確認網址
  await expect(page.getByText("掛失申請書.pdf")).toBeVisible(); // 看得到文件
  await expect(page.getByText("2026-12-28 15:20")).toBeVisible(); // 時間已轉成畫面格式
});

test("TC-002 只顯示有權限的按鈕", async ({ page }) => { // 一個測試情境
  await mockBase(page, [functionIds.documentListPage, functionIds.previewDocument]); // 只能查看與預覽
  await page.goto("/documents"); // 開啟頁面
  await expect(page.getByRole("button", { name: "預覽" })).toBeVisible(); // 有預覽
  await expect(page.getByRole("button", { name: "版本" })).toHaveCount(0); // 沒有版本管理功能就看不到，例如經辦
  await expect(page.getByRole("button", { name: "上傳文件" })).toHaveCount(0); // 沒有上傳
});

test("TC-003 沒有頁面權限時顯示提示", async ({ page }) => { // 一個測試情境
  await mockBase(page, []); // 沒有任何功能
  await page.goto("/documents"); // 直接輸入網址
  await expect(page.getByText("您沒有查看此頁面的權限。")).toBeVisible(); // 顯示提示
});

test("TC-004 後端尚未完成時顯示訊息並可重試", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.route("**/api/share/documents?*", (route) => fail(route, 501, "NOT_IMPLEMENTED")); // 模擬尚未完成 // 攔截這支 API
  await page.goto("/documents"); // 開啟頁面
  await expect(page.getByText(/此功能尚未開放/)).toBeVisible(); // 顯示訊息
  await expect(page.getByRole("button", { name: "重新載入" })).toBeVisible(); // 可以重試
});

test("TC-005 查詢時只送出有填寫的條件", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.goto("/documents"); // 開啟頁面
  await page.getByLabel("文件名稱").fill("申請書"); // 輸入關鍵字
  const request = page.waitForRequest((item) => item.url().includes("name=")); // 等待帶有條件的請求
  await page.getByRole("button", { name: "查詢" }).click(); // 按下查詢
  const params = new URL((await request).url()).searchParams; // 取出送出的條件
  expect(params.get("name")).toBe("申請書"); // 有送出關鍵字
  expect(params.get("pageNumber")).toBe("1"); // 從第一頁開始
  expect(params.has("businessType")).toBe(false); // 沒有填寫的不送出
});

test("TC-006 檔案不符合規則時不可上傳", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.route("**/api/upload/documents/upload-rules/query", (route) => reply(route, rules)); // 上傳規則 // 攔截這支 API
  await page.goto("/documents"); // 開啟頁面
  await page.getByRole("button", { name: "上傳文件" }).click(); // 開啟彈窗
  const input = page.locator('input[type="file"]'); // 選檔欄位

  await input.setInputFiles([createFile("a.exe", 10)]); // 不允許的類型
  await expect(page.getByText("a.exe：不允許的檔案類型")).toBeVisible(); // 顯示原因
  await input.setInputFiles([createFile("a.pdf", 1000), createFile("b.pdf", 1000)]); // 單檔沒問題，但合計太大
  await expect(page.getByText(/檔案總容量不可超過/)).toBeVisible(); // 顯示原因
  await expect(page.getByRole("button", { name: "上傳", exact: true })).toBeDisabled(); // 不能送出
});

test("TC-007 上傳失敗後重試，使用相同的識別碼", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.route("**/api/upload/documents/upload-rules/query", (route) => reply(route, rules)); // 上傳規則 // 攔截這支 API
  const keys: string[] = []; // 記錄每次送出的識別碼
  const bodies: string[] = []; // 記錄每次送出的內容
  await page.route("**/api/upload/documents/post", (route) => { // 攔截這支 API
    keys.push(route.request().headers()["idempotency-key"] ?? ""); // 取出識別碼
    bodies.push(route.request().postDataBuffer()?.toString("utf8") ?? ""); // 取出內容
    return keys.length === 1 ? fail(route, 503, "") : reply(route, {}); // 第一次失敗，第二次成功
  });

  await page.goto("/documents"); // 開啟頁面
  await page.getByRole("button", { name: "上傳文件" }).click(); // 開啟彈窗
  await page.getByRole("dialog").getByRole("combobox").first().click(); // 開啟業務種類選單
  await page.getByRole("option", { name: "股票掛失" }).click(); // 選擇業務種類
  await page.getByRole("dialog").getByLabel("業務流水號").fill("A-001"); // 輸入流水號
  await page.locator('input[type="file"]').setInputFiles([createFile("a.pdf", 100)]); // 選擇檔案
  const submit = page.getByRole("button", { name: "上傳", exact: true }); // 上傳按鈕
  await submit.click(); // 第一次上傳
  await expect(page.getByText("服務暫時無法使用，請稍後再試。")).toBeVisible(); // 顯示失敗原因
  await submit.click(); // 重試
  await expect(page.getByText("上傳完成")).toBeVisible(); // 顯示成功
  await expect(page.getByRole("dialog")).toHaveCount(0); // 彈窗已關閉

  expect(keys[0]).toHaveLength(32); // 有產生識別碼
  expect(keys[1]).toBe(keys[0]); // 重試使用同一個
  expect(bodies[0]).toContain('name="BusinessType"'); // 欄位名稱與後端一致
  expect(bodies[0]).toContain('name="Files"; filename="a.pdf"'); // 有送出檔案
});

test("TC-008 在版本管理中刪除指定版本", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  // 兩個版本；刪除後只留下 v2。
  let versions = [2, 1].map((versionNumber) => ({
    versionNumber, // 版本號
    originalName: `版本${versionNumber}.pdf`, // 檔名
    createdByName: "王小明", // 上傳的人
    createdAt: "2026-12-01T09:00:00", // 上傳時間
  }));
  const bodies: unknown[] = []; // 記錄每次送出的內容
  await page.route("**/api/edit/documents/versions/query?*", (route) => reply(route, versions)); // 回傳目前的版本
  await page.route("**/api/edit/documents/versions/delete", (route) => { // 攔截這支 API
    const body = route.request().postDataJSON() as { versionNumber: number }; // 取出內容
    bodies.push(body); // 記錄內容
    versions = versions.filter((version) => version.versionNumber !== body.versionNumber); // 移除指定版本
    return reply(route, null); // 刪除成功
  });

  await page.goto("/documents"); // 開啟頁面
  await expect(page.getByRole("button", { name: "刪除" })).toHaveCount(0); // 清單上沒有刪除按鈕
  await page.getByRole("button", { name: "版本" }).click(); // 開啟版本管理
  await page.getByRole("button", { name: "刪除" }).nth(1).click(); // 刪除第二列的 v1
  await expect(page.getByText("確定要刪除 v1 嗎？其他版本不受影響。")).toBeVisible(); // 出現確認視窗
  expect(bodies).toEqual([]); // 確認前不可送出
  await page.getByRole("dialog").last().getByRole("button", { name: "刪除" }).click(); // 確認刪除
  await expect(page.getByText("已刪除 v1")).toBeVisible(); // 顯示成功
  await expect(page.getByText("版本1.pdf")).toHaveCount(0); // v1 已消失
  await expect(page.getByText("版本2.pdf")).toBeVisible(); // v2 還在

  await page.getByRole("button", { name: "刪除" }).click(); // 刪除剩下的 v2
  await expect(page.getByText(/最後一個版本，刪除後整份文件也會從清單移除/)).toBeVisible(); // 提醒文件會消失
  await page.getByRole("dialog").last().getByRole("button", { name: "刪除" }).click(); // 確認刪除
  await expect(page.getByRole("dialog")).toHaveCount(0); // 版本管理也關閉
  // 兩次都送出正確的版本號。
  expect(bodies).toEqual([
    { documentId: sampleDocument.documentId, versionNumber: 1 }, // 第一次刪除 v1
    { documentId: sampleDocument.documentId, versionNumber: 2 }, // 第二次刪除 v2
  ]);
});

test("TC-009 查看版本並上傳新版本", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.route("**/api/edit/documents/versions/query?*", (route) => // 攔截這支 API
    // 回傳一個歷史版本。
    reply(route, [{ versionNumber: 1, originalName: "舊版.pdf", createdByName: "王小明", createdAt: "2026-12-01T09:00:00" }]),
  );
  await page.route("**/api/edit/documents/versions/upload", (route) => reply(route, {})); // 上傳成功 // 攔截這支 API
  await page.goto("/documents"); // 開啟頁面
  await page.getByRole("button", { name: "版本" }).click(); // 開啟版本彈窗
  await expect(page.getByText("v1　舊版.pdf")).toBeVisible(); // 看得到歷史版本
  await page.locator('input[type="file"]').setInputFiles(createFile("新版.pdf", 100)); // 選擇新版本
  await page.getByRole("button", { name: "上傳新版本" }).click(); // 上傳
  await expect(page.getByText("新版本已上傳")).toBeVisible(); // 顯示成功
});

test("TC-010 分享給群組並撤銷", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  let created: unknown = null; // 記錄建立分享的內容
  let revoked: unknown = null; // 記錄撤銷分享的內容
  await page.route("**/api/share/documents/shares/history?*", (route) => // 攔截這支 API
    // 回傳一筆分享紀錄。
    reply(route, [
      { shareId: "s1", groupNumber: "90003", groupName: "乙部經辦", canPreview: true, canDownload: false, expiresAt: null }, // 可預覽、不可下載、不限期
    ]),
  );
  await page.route("**/api/share/documents/shares/settings", (route) => { // 攔截這支 API
    created = route.request().postDataJSON(); // 取出內容
    return reply(route, null); // 分享成功
  });
  await page.route("**/api/share/delete", (route) => { // 攔截這支 API
    revoked = route.request().postDataJSON(); // 取出內容
    return reply(route, null); // 撤銷成功
  });

  await page.goto("/documents"); // 開啟頁面
  await page.getByRole("button", { name: "分享" }).click(); // 開啟分享彈窗
  await expect(page.getByText("可預覽，不限期")).toBeVisible(); // 看得到分享紀錄
  await page.getByLabel("群組編號").fill("90004"); // 輸入群組
  await page.getByLabel(/到期日/).fill("2027-01-31"); // 選擇到期日
  await page.getByRole("dialog").getByRole("button", { name: "分享", exact: true }).click(); // 送出
  await expect(page.getByText("分享完成")).toBeVisible(); // 顯示成功
  expect(created).toEqual({ // 確認送出的內容
    documentId: "doc-001", // 文件
    groupNumber: "90004", // 群組
    canPreview: true, // 可以預覽
    canDownload: false, // 不可下載
    expiresAt: "2027-01-31T23:59:59", // 到期日當天仍有效
  });

  await page.getByRole("button", { name: "撤銷" }).click(); // 按下紀錄的撤銷
  await page.getByRole("dialog").last().getByRole("button", { name: "撤銷" }).click(); // 確認撤銷
  await expect(page.getByText("已撤銷分享")).toBeVisible(); // 顯示成功
  expect(revoked).toEqual({ shareId: "s1" }); // 送出正確的紀錄
});

test("TC-011 預覽圖片，無法預覽的類型顯示提示", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  let contentType = "image/png"; // 先模擬圖片
  await page.route("**/api/share/documents/preview?*", (route) => route.fulfill({ contentType, body: "x" })); // 回傳檔案 // 攔截這支 API
  await page.goto("/documents"); // 開啟頁面
  await page.getByRole("button", { name: "預覽" }).click(); // 開啟預覽
  await expect(page.locator("img[alt='掛失申請書.pdf']")).toHaveCount(1); // 使用圖片顯示
  await page.getByRole("button", { name: "關閉" }).click(); // 關閉彈窗
  contentType = "application/msword"; // 改成 Word
  await page.getByRole("button", { name: "預覽" }).click(); // 再次開啟
  await expect(page.getByText("此類型無法直接預覽，請下載後查看。")).toBeVisible(); // 顯示提示
});

test("TC-012 下載文件", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  await page.route("**/api/share/documents/download?*", (route) => // 攔截這支 API
    route.fulfill({ contentType: "application/pdf", body: "%PDF" }), // 回傳檔案內容
  );
  await page.goto("/documents"); // 開啟頁面
  const download = page.waitForEvent("download"); // 等待瀏覽器開始下載
  await page.getByRole("button", { name: "下載" }).click(); // 按下下載
  expect((await download).suggestedFilename()).toBe("掛失申請書.pdf"); // 檔名正確
});

test("TC-013 任何畫面寬度都沒有橫向卷軸", async ({ page }) => { // 一個測試情境
  await mockBase(page, allIds); // 準備假後端
  const longName = `${"very_long_file_name_".repeat(6)}.pdf`; // 很長而且沒有空白的檔名
  await page.route("**/api/share/documents?*", (route) => // 攔截這支 API
    reply(route, { items: [{ ...sampleDocument, name: longName }], totalCount: 1 }), // 回傳很長的檔名
  );

  // 依序測試手機、平板與電腦的寬度。
  for (const width of [360, 600, 768, 899, 900, 1024, 1280, 1920]) {
    await page.setViewportSize({ width, height: 800 }); // 調整視窗大小
    await page.goto("/documents"); // 開啟頁面
    await expect(page.getByText(longName)).toBeVisible(); // 等待清單出現
    // 找出內容比自己還寬、而且可以左右捲動的元素。
    const scrollable = await page.evaluate(() =>
      [...document.querySelectorAll("*")] // 檢查畫面上所有元素
        .filter((element) => element.scrollWidth > element.clientWidth + 1 && /auto|scroll/.test(getComputedStyle(element).overflowX)) // 會出現橫向卷軸
        .map((element) => element.className.toString()), // 回傳名稱，失敗時方便找出原因
    );
    expect(scrollable, `寬度 ${width}`).toEqual([]); // 不可以有任何一個
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth), `寬度 ${width}`).toBe(true); // 整個網頁也不可超出
  }
});
