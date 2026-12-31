// ============================================================================
// 檔案：mock/mockApi.ts
// 用途：模擬後端的資料與規則。不依賴 Vite 或 Node.js，因此開發網站與單一 HTML 版都能使用。
// 　　　資料只存在記憶體，重新整理或重新啟動後會恢復成初始內容。後端完成後，整個 mock 資料夾都可以移除。
// 說明：包含測試帳號、文件、版本與分享資料，並模擬權限檢查
// 使用：npm run dev:mock 與展示版 HTML
// 注意：不是正式後端；這裡通過不代表後端已完成
// ============================================================================

import { functionIds } from "../src/constants/functionIds"; // 功能編號，與畫面使用同一份

// ===== 資料格式 =====

/** 模擬後端收到的請求。 */
export interface MockRequest {
  method: string; // GET 或 POST
  url: URL; // 完整網址，包含查詢條件
  userId?: string; // 目前的測試帳號；沒有時使用甲部經辦
  body: Response; // 請求內容；借用 Response 解析 JSON 或表單
}

/** 模擬後端送出的回應。 */
export interface MockResponse {
  status: number; // HTTP 狀態碼
  contentType: string; // 內容的類型
  body: string | Uint8Array; // JSON 文字或檔案內容
}

/** 測試帳號。 */
interface MockUser {
  userId: string; // 員工代號
  userName: string; // 員工姓名
  departmentId: string; // 部門代號
  departmentName: string; // 部門名稱
  groupNumber: string; // 群組編號
  isManager: boolean; // 是否為主管；只用來準備假資料的功能清單
}

/** 文件的一個版本。 */
interface MockVersion {
  versionNumber: number; // 版本號
  originalName: string; // 檔名
  createdByName: string; // 上傳的人
  createdAt: string; // 上傳時間
  content: Uint8Array; // 檔案內容
}

/** 一份文件；versions 的第一筆是最新版本。 */
interface MockDocument {
  documentId: string; // 文件識別碼
  businessType: string; // 業務種類
  businessNumber: string; // 業務流水號
  departmentId: string; // 所屬部門代號
  departmentName: string; // 所屬部門名稱
  versions: MockVersion[]; // 所有版本
  lastVersionNumber: number; // 用過的最大版本號；刪除後也不重複使用
}

/** 一筆分享紀錄。 */
interface MockShare {
  shareId: string; // 分享紀錄識別碼
  documentId: string; // 文件識別碼
  groupNumber: string; // 分享對象
  canPreview: boolean; // 是否可以預覽
  canDownload: boolean; // 是否可以下載
  expiresAt: string | null; // 到期時間；null 代表不限期
}

/** 模擬後端回傳的錯誤。 */
class MockError extends Error {
  constructor( // 建立錯誤時要提供的資料
    readonly status: number, // HTTP 狀態碼
    readonly errorCode: string, // 錯誤代碼
    readonly fieldErrors: Record<string, string[]> | null = null, // 欄位錯誤
  ) {
    super(errorCode); // 設定錯誤名稱
  }
}

// ===== 初始資料 =====

let lastId = 0; // 最後使用的編號

/** 產生不重複的識別碼。 */
function createMockId(): string {
  lastId += 1; // 每次加 1
  return `mock-${lastId}`; // 例如 mock-1
}

/** 測試帳號，代號與群組編號和 Fsp 後端的開發設定相同。 */
const users: MockUser[] = [
  { userId: "staff01", userName: "模擬甲部經辦", departmentId: "DEPT_A", departmentName: "甲部", groupNumber: "90001", isManager: false }, // 預設帳號
  { userId: "manager01", userName: "模擬甲部主管", departmentId: "DEPT_A", departmentName: "甲部", groupNumber: "90002", isManager: true }, // 可以使用版本管理
  { userId: "staff02", userName: "模擬乙部經辦", departmentId: "DEPT_B", departmentName: "乙部", groupNumber: "90003", isManager: false }, // 測試跨部門
  { userId: "manager02", userName: "模擬乙部主管", departmentId: "DEPT_B", departmentName: "乙部", groupNumber: "90004", isManager: true }, // 測試跨部門
];

/** 初始文件：甲部 23 份（可以測試換頁）、乙部 1 份。 */
const documents: MockDocument[] = [
  createDocument("股票掛失申請書_股東陳大文.pdf", "股票掛失", "A-0001", users[0]!, 2), // 有兩個版本
  createDocument("外資股東股利扣繳清冊.xlsx", "股利發放", "A-0002", users[0]!, 1), // 不能直接預覽的類型
  createDocument("股東常會委託書審查表.docx", "股東會作業", "A-0003", users[1]!, 1), // 不能直接預覽的類型
  createDocument("乙部印鑑變更申請書.pdf", "印鑑變更", "B-0001", users[2]!, 1), // 乙部的文件
  // 再產生 20 份，讓清單超過一頁。
  ...Array.from({ length: 20 }, (_, index) =>
    createDocument(`印鑑變更申請書_${index + 1}.pdf`, "印鑑變更", `A-${String(index + 101)}`, users[0]!, 1), // 檔名與流水號依序編號
  ),
];

/** 初始分享：乙部的文件分享給甲部經辦，只能預覽、不能下載。 */
let shares: MockShare[] = [
  { shareId: createMockId(), documentId: documents[3]!.documentId, groupNumber: "90001", canPreview: true, canDownload: false, expiresAt: null }, // 用來測試權限差異
];

/** 建立一份初始文件。 */
function createDocument(name: string, businessType: string, businessNumber: string, user: MockUser, versionCount: number): MockDocument {
  // 由新到舊產生版本。
  const versions = Array.from({ length: versionCount }, (_, index) => createVersion(name, versionCount - index, user, createPdf()));
  return { documentId: createMockId(), businessType, businessNumber, departmentId: user.departmentId, departmentName: user.departmentName, versions, lastVersionNumber: versionCount }; // 組成文件
}

/** 建立一個版本。 */
function createVersion(originalName: string, versionNumber: number, user: MockUser, content: Uint8Array): MockVersion {
  return { versionNumber, originalName, createdByName: user.userName, createdAt: getLocalTime(), content }; // 時間為目前時間
}

/** 取得當地時間，格式與後端相同，例如 2026-12-30T17:40:00。 */
function getLocalTime(): string {
  const now = new Date(); // 目前時間
  return new Date(now.getTime() - now.getTimezoneOffset() * 60_000).toISOString().slice(0, 19); // 轉成當地時間並去掉時區
}

/** 產生一份簡單的 PDF，讓預覽功能有內容可以顯示。 */
function createPdf(): Uint8Array {
  const text = "BT /F1 28 Tf 72 720 Td (Mock document preview) Tj ET"; // PDF 的文字指令；內建字型不支援中文，因此使用英文
  const objects = [ // PDF 由多個物件組成
    "<< /Type /Catalog /Pages 2 0 R >>", // 文件
    "<< /Type /Pages /Kids [3 0 R] /Count 1 >>", // 頁面清單
    "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>", // A4 頁面
    `<< /Length ${text.length} >>\nstream\n${text}\nendstream`, // 頁面內容
    "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>", // 字型
  ];
  let pdf = "%PDF-1.4\n"; // PDF 的開頭
  const offsets: string[] = []; // 每個物件的位置
  // 依序加入物件。
  objects.forEach((object, index) => {
    offsets.push(`${String(pdf.length).padStart(10, "0")} 00000 n \n`); // 記錄目前位置
    pdf += `${index + 1} 0 obj\n${object}\nendobj\n`; // 加入物件
  });
  const start = pdf.length; // 位置表的起點
  pdf += `xref\n0 6\n0000000000 65535 f \n${offsets.join("")}trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n${start}\n%%EOF`; // 加入位置表與結尾
  return new TextEncoder().encode(pdf); // 轉成檔案內容
}

// ===== 權限 =====

/** 只有主管可以使用的功能：版本管理的查詢、下載、上傳新版本與刪除。 */
const managerOnlyIds: number[] = [
  functionIds.getVersions, // 查詢版本清單；沒有這個功能就看不到「版本」按鈕
  functionIds.downloadHistoryVersion, // 下載歷史版本
  functionIds.uploadVersion, // 上傳新版本
  functionIds.deleteVersion, // 刪除指定版本
];

/** 取得可以使用的功能：主管可以使用全部，經辦不能使用版本管理。 */
function getFunctionIds(user: MockUser): number[] {
  const allIds: number[] = Object.values(functionIds); // 所有功能
  return user.isManager ? allIds : allIds.filter((id) => !managerOnlyIds.includes(id)); // 經辦要扣除主管專用的功能
}

/** 檢查功能權限，沒有時回傳 403。 */
function requireFunction(user: MockUser, id: number): void {
  if (!getFunctionIds(user).includes(id)) throw new MockError(403, "FORBIDDEN"); // 沒有功能
}

/** 取得這個人對文件的權限：同部門擁有全部權限，其他部門要看有效的分享。 */
function getAccess(user: MockUser, document: MockDocument): { isOwner: boolean; canPreview: boolean; canDownload: boolean } {
  if (document.departmentId === user.departmentId) return { isOwner: true, canPreview: true, canDownload: true }; // 同部門
  // 找出分享給自己群組，而且還沒到期的紀錄。
  const valid = shares.filter(
    (share) => // 以下條件全部成立才有效
      share.documentId === document.documentId && // 這份文件
      share.groupNumber === user.groupNumber && // 分享給自己的群組
      (!share.expiresAt || new Date(share.expiresAt) > new Date()), // 不限期或尚未到期
  );
  return { isOwner: false, canPreview: valid.some((share) => share.canPreview), canDownload: valid.some((share) => share.canDownload) }; // 任一筆允許即可
}

/** 是否看得到這份文件。 */
function canView(user: MockUser, document: MockDocument): boolean {
  const access = getAccess(user, document); // 取得權限
  return access.canPreview || access.canDownload; // 有任何一種權限就看得到
}

/** 找出文件；不存在時回傳 404，看不到時回傳 403。 */
function findDocument(user: MockUser, documentId: unknown): MockDocument {
  const document = documents.find((item) => item.documentId === documentId); // 依識別碼尋找
  if (!document) throw new MockError(404, "NOT_FOUND"); // 不存在或已刪除
  if (!canView(user, document)) throw new MockError(403, "FORBIDDEN"); // 沒有權限
  return document; // 找到文件
}

// ===== 組成回應 =====

/** 組成 JSON 回應，格式與後端 ApiResponse 相同。 */
function createJsonResponse(status: number, body: object): MockResponse {
  const content = { success: status < 400, errorCode: "", message: "", data: null, fieldErrors: null, traceId: "mock", ...body }; // body 會覆蓋預設值
  return { status, contentType: "application/json; charset=utf-8", body: JSON.stringify(content) }; // 轉成文字
}

/** 模擬後端回傳的檔案；使用類別才能和一般資料區分。 */
class MockFile {
  constructor(readonly response: MockResponse) {} // 存放檔案回應
}

/** 組成檔案回應。 */
function createFileResponse(version: MockVersion): MockFile {
  const extension = version.originalName.split(".").pop()?.toLowerCase() ?? ""; // 取得副檔名
  const types: Record<string, string> = { pdf: "application/pdf", jpg: "image/jpeg", jpeg: "image/jpeg", png: "image/png" }; // 可以預覽的類型
  return new MockFile({ status: 200, contentType: types[extension] ?? "application/octet-stream", body: version.content }); // 其他類型視為一般檔案
}

// ===== 各支 API =====

/** 執行 API；回傳一般資料或檔案。 */
async function execute(request: MockRequest, user: MockUser): Promise<unknown> {
  const query = request.url.searchParams; // 網址後面的查詢條件
  const documentId = query.get("documentId"); // 多數 API 都會用到的文件識別碼

  // 依「方法＋路徑」決定執行哪一段。
  switch (`${request.method} ${request.url.pathname}`) {
    // ----- 人員四：登入身分 -----
    case "GET /api/me": // 登入身分
      return { // 目前測試帳號的資料
        userId: user.userId, // 員工代號
        userName: user.userName, // 員工姓名
        departmentId: user.departmentId, // 部門代號
        departmentName: user.departmentName, // 部門名稱
        groups: [{ groupNumber: user.groupNumber, groupName: user.userName, departmentId: user.departmentId }], // 所屬群組
        functionIds: getFunctionIds(user), // 可用功能
      };

    // ----- 人員一：上傳 -----
    case "GET /api/upload/documents/upload-rules/query": // 上傳規則
      return { // 固定的規則
        allowedExtensions: [".pdf", ".docx", ".xlsx", ".jpg", ".jpeg"], // 可以上傳的類型
        maxFileSizeBytes: 10 * 1024 * 1024, // 單檔 10 MB
        maxTotalSizeBytes: 10 * 1024 * 1024, // 合計 10 MB
        maxFileCount: 5, // 最多 5 個
      };

    case "POST /api/upload/documents/post": { // 多檔上傳
      requireFunction(user, functionIds.uploadDocuments); // 檢查功能權限
      const form = await request.body.formData(); // 讀取表單
      const files = form.getAll("Files") as File[]; // 取出所有檔案
      if (files.length === 0) throw new MockError(400, "VALIDATION_ERROR", { files: ["請至少選取一個檔案"] }); // 沒有檔案
      // 每個檔案建立一份文件。
      for (const file of files) {
        const content = new Uint8Array(await file.arrayBuffer()); // 讀取檔案內容
        // 新文件放在最前面。
        documents.unshift({
          documentId: createMockId(), // 文件識別碼
          businessType: String(form.get("BusinessType")), // 業務種類
          businessNumber: String(form.get("BusinessNumber")), // 業務流水號
          departmentId: user.departmentId, // 上傳者的部門
          departmentName: user.departmentName, // 上傳者的部門名稱
          versions: [createVersion(file.name, 1, user, content)], // 第一個版本
          lastVersionNumber: 1, // 已使用版本號 1
        });
      }
      return null; // 不需要回傳資料
    }

    // ----- 人員二：版本與刪除 -----
    case "GET /api/edit/documents/versions/query": // 查詢版本清單
      requireFunction(user, functionIds.getVersions); // 檢查功能權限
      return findDocument(user, documentId).versions.map(({ content: _, ...version }) => version); // 不回傳檔案內容

    case "GET /api/edit/documents/versions/download/history": { // 下載歷史版本
      requireFunction(user, functionIds.downloadHistoryVersion); // 檢查功能權限
      const document = findDocument(user, documentId); // 找出文件
      if (!getAccess(user, document).canDownload) throw new MockError(403, "FORBIDDEN"); // 檢查下載權限
      const version = document.versions.find((item) => item.versionNumber === Number(query.get("versionNumber"))); // 找出版本
      if (!version) throw new MockError(404, "NOT_FOUND"); // 版本不存在
      return createFileResponse(version); // 送出檔案
    }

    case "POST /api/edit/documents/versions/upload": { // 上傳新版本
      requireFunction(user, functionIds.uploadVersion); // 檢查功能權限
      const form = await request.body.formData(); // 讀取表單
      const document = findDocument(user, form.get("DocumentId")); // 找出文件
      if (!getAccess(user, document).isOwner) throw new MockError(403, "FORBIDDEN"); // 只有同部門可以改版
      const file = form.get("File") as File; // 新版本的檔案
      const content = new Uint8Array(await file.arrayBuffer()); // 讀取檔案內容
      document.lastVersionNumber += 1; // 使用下一個版本號
      document.versions.unshift(createVersion(file.name, document.lastVersionNumber, user, content)); // 新版本放在最前面
      return null; // 不需要回傳資料
    }

    case "POST /api/edit/documents/versions/delete": { // 刪除指定版本
      requireFunction(user, functionIds.deleteVersion); // 檢查功能權限
      const body = (await request.body.json()) as { documentId: string; versionNumber: number }; // 讀取內容
      const document = findDocument(user, body.documentId); // 找出文件
      if (!getAccess(user, document).isOwner) throw new MockError(403, "FORBIDDEN"); // 只有同部門可以刪除
      if (!document.versions.some((version) => version.versionNumber === body.versionNumber)) throw new MockError(404, "NOT_FOUND"); // 版本不存在
      document.versions = document.versions.filter((version) => version.versionNumber !== body.versionNumber); // 只移除指定的版本
      if (document.versions.length === 0) documents.splice(documents.indexOf(document), 1); // 沒有任何版本時，文件也從清單移除
      return null; // 不需要回傳資料
    }

    // ----- 人員三：查詢、預覽、下載與分享 -----
    case "GET /api/share/documents": { // 查詢文件清單
      const from = query.get("createdFrom"); // 建立日期起日
      const to = query.get("createdTo"); // 建立日期迄日
      // 留下看得到而且符合條件的文件。
      const matched = documents.filter((document) => {
        const createdDate = document.versions[document.versions.length - 1]!.createdAt.slice(0, 10); // 第一版的日期就是建立日期
        return ( // 以下條件全部成立才列出
          canView(user, document) && // 有權限
          document.versions[0]!.originalName.includes(query.get("name") ?? "") && // 名稱包含關鍵字
          document.businessNumber.includes(query.get("businessNumber") ?? "") && // 流水號包含關鍵字
          (!query.get("businessType") || document.businessType === query.get("businessType")) && // 業務種類相同
          (!from || createdDate >= from) && // 不早於起日
          (!to || createdDate <= to) // 不晚於迄日
        );
      });
      const pageSize = Number(query.get("pageSize") ?? 20); // 每頁筆數
      const start = (Number(query.get("pageNumber") ?? 1) - 1) * pageSize; // 這一頁從第幾筆開始
      // 轉成清單需要的欄位。
      const items = matched.slice(start, start + pageSize).map((document) => ({
        documentId: document.documentId, // 文件識別碼
        name: document.versions[0]!.originalName, // 目前版本的檔名
        businessType: document.businessType, // 業務種類
        businessNumber: document.businessNumber, // 業務流水號
        currentVersion: document.versions[0]!.versionNumber, // 目前版本號
        departmentName: document.departmentName, // 所屬部門
        createdByName: document.versions[document.versions.length - 1]!.createdByName, // 第一版的上傳者
        createdAt: document.versions[document.versions.length - 1]!.createdAt, // 第一版的時間
      }));
      return { items, totalCount: matched.length }; // 這一頁的資料與總筆數
    }

    case "GET /api/share/documents/preview": { // 預覽
      const document = findDocument(user, documentId); // 找出文件
      if (!getAccess(user, document).canPreview) throw new MockError(403, "FORBIDDEN"); // 檢查預覽權限
      return createFileResponse(document.versions[0]!); // 送出目前版本
    }

    case "GET /api/share/documents/download": { // 下載
      const document = findDocument(user, documentId); // 找出文件
      if (!getAccess(user, document).canDownload) throw new MockError(403, "FORBIDDEN"); // 檢查下載權限
      return createFileResponse(document.versions[0]!); // 送出目前版本
    }

    case "GET /api/share/documents/shares/history": { // 分享紀錄
      const document = findDocument(user, documentId); // 找出文件
      // 找出這份文件的分享，並補上群組名稱。
      return shares
        .filter((share) => share.documentId === document.documentId) // 只取這份文件
        .map((share) => ({ ...share, groupName: users.find((item) => item.groupNumber === share.groupNumber)?.userName ?? "" })); // 補上名稱
    }

    case "POST /api/share/documents/shares/settings": { // 建立分享
      requireFunction(user, functionIds.createShare); // 檢查功能權限
      const body = (await request.body.json()) as Omit<MockShare, "shareId">; // 讀取內容
      const access = getAccess(user, findDocument(user, body.documentId)); // 取得自己的權限
      // 群組必須存在。
      if (!users.some((item) => item.groupNumber === body.groupNumber)) {
        throw new MockError(400, "VALIDATION_ERROR", { groupNumber: ["找不到這個群組，請輸入 90001～90004"] }); // 提示可用的編號
      }
      // 再分享時，不可給出自己沒有的權限。
      if ((body.canPreview && !access.canPreview) || (body.canDownload && !access.canDownload)) throw new MockError(403, "FORBIDDEN");
      const existing = shares.find((share) => share.documentId === body.documentId && share.groupNumber === body.groupNumber); // 是否已分享給同一群組
      if (existing) Object.assign(existing, body); // 已分享過：更新內容
      else shares.push({ ...body, shareId: createMockId() }); // 尚未分享：新增一筆
      return null; // 不需要回傳資料
    }

    case "POST /api/share/delete": { // 撤銷分享
      requireFunction(user, functionIds.revokeShare); // 檢查功能權限
      const body = (await request.body.json()) as { shareId: string }; // 讀取內容
      const share = shares.find((item) => item.shareId === body.shareId); // 找出分享紀錄
      if (!share) throw new MockError(404, "NOT_FOUND"); // 不存在
      if (!getAccess(user, findDocument(user, share.documentId)).isOwner) throw new MockError(403, "FORBIDDEN"); // 只有同部門可以撤銷
      shares = shares.filter((item) => item !== share); // 移除紀錄
      return null; // 不需要回傳資料
    }

    // ----- 其他路徑 -----
    default:
      throw new MockError(404, "NOT_FOUND"); // 沒有這支 API
  }
}

/** 模擬後端的入口：收到請求後執行 API，並把結果或錯誤轉成回應。 */
export async function handleMockRequest(request: MockRequest): Promise<MockResponse> {
  const user = users.find((item) => item.userId === request.userId) ?? users[0]!; // 沒有指定時使用甲部經辦

  try { // 執行 API
    const data = await execute(request, user); // 取得結果
    return data instanceof MockFile ? data.response : createJsonResponse(200, { data }); // 檔案直接回傳，其他包成 JSON
  } catch (error) { // API 執行失敗
    // 預期內的錯誤，例如沒有權限。
    if (error instanceof MockError) return createJsonResponse(error.status, { errorCode: error.errorCode, fieldErrors: error.fieldErrors });
    console.error("[模擬後端]", error); // 模擬程式本身的錯誤
    return createJsonResponse(500, { errorCode: "UNEXPECTED_ERROR" }); // 回傳系統錯誤
  }
}
