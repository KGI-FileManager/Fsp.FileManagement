# 檔案管理平台 Client

股務代理部檔案管理平台的前端。使用 Vue 3、TypeScript 與 Vuetify，搭配 Fsp.FileManagement 後端 API。

這一份由「檔案管理靜態頁」與 Client 兩版整合：採用單一文件管理中心頁面，並把各功能拆成獨立元件，讓四個人可以分開修改。

## 1. 啟動

需要先安裝 Node.js 24。兩種方式擇一執行，再開啟 `http://localhost:5173`。

### 後端還沒完成時：使用模擬資料

```powershell
npm install
npm run dev:mock
```

不需要啟動後端，所有畫面都能操作。資料只存在記憶體，重新啟動就會恢復。可分享的群組編號是 90001～90004。

模擬資料寫在 `mock/mockApi.ts`，正式建置不會包含；後端完成後可以移除 `mock` 資料夾，以及 `vite.config.ts`、`package.json`、`tsconfig.json` 中的相關設定。

### 後端完成後：連接真正的後端

```powershell
npm install
npm run dev
```

後端要同時在 `http://localhost:5090` 執行，否則會顯示服務無法使用。

第一次執行 `npm install` 會產生 `package-lock.json`，請一起提交到 Git，讓每個人的套件版本相同。

| 指令 | 用途 |
| --- | --- |
| `npm run dev` | 啟動開發網站，存檔後自動更新畫面 |
| `npm run dev:mock` | 使用模擬資料啟動，不需要後端 |
| `npm run type-check` | 檢查型別錯誤，提交前執行 |
| `npm run test` | 執行自動測試，不需要啟動後端；第一次先執行 `npx playwright install chromium` |
| `npm run build` | 產生正式環境使用的 `dist` 資料夾 |

## 2. 使用的套件

| 套件 | 用途 |
| --- | --- |
| `vue` | 建立畫面 |
| `vue-router` | 切換頁面 |
| `pinia` | 存放全站共用的資料，例如登入身分 |
| `vuetify`、`@mdi/font` | 畫面元件與圖示 |
| `axios` | 呼叫後端 API |
| `vite`、`@vitejs/plugin-vue` | 開發網站與建置 |
| `typescript`、`vue-tsc`、`@types/node` | 檢查型別 |
| `@playwright/test` | 自動操作瀏覽器進行測試 |

## 3. 資料夾

```text
src/
├─ main.ts                程式起點
├─ api/                   全站共用的 Axios 設定、錯誤格式
├─ components/ui/         共用元件：彈窗外框、確認視窗、錯誤訊息、載入中、通知
├─ constants/             功能編號、錯誤訊息文字、業務種類
├─ layouts/               上方標題列與選單
├─ modules/
│  ├─ documents/          文件管理中心
│  └─ permission/         測試身分頁，只在開發環境出現
├─ plugins/               Vuetify 企業配色
├─ router/                自動收集各模組的頁面
├─ store/                 登入身分與權限、通知
├─ types/                 共用型別
└─ utils/                 檔案與日期小工具
```

`src` 以外，`mock/` 是模擬後端，`tests/` 是自動測試。

## 4. 四個人的分工

| 人員 | 負責的檔案 |
| --- | --- |
| 人員一 Upload | `UploadDialog.vue`、`uploadApi.ts`、`uploadService.ts` |
| 人員二 Edit | `VersionDialog.vue`、`editApi.ts`、`editService.ts` |
| 人員三 Share | `DocumentsPage.vue`、`DocumentSearchFilter.vue`、`DocumentTable.vue`、`PreviewDialog.vue`、`ShareDialog.vue`、`shareApi.ts`、`shareService.ts` |
| 人員四 Permission | `store/session.ts`、`constants/functionIds.ts`、`modules/permission` |

`DocumentsPage.vue` 和 `types.ts` 是共用檔案，修改前先告知其他人。

## 5. 程式怎麼運作

資料固定依照這個順序傳遞，出錯時可以一層一層檢查：

```text
頁面或彈窗  →  services  →  api  →  client.ts  →  後端
（顯示）      （處理資料）  （路徑）  （Axios）
```

- 頁面不可直接使用 Axios，也不可自行解讀 HTTP 狀態碼。
- 按鈕是否顯示，一律使用 `session.can(功能編號)`，不可判斷是不是主管。
- 隱藏按鈕只是畫面效果，真正的權限由後端檢查。

### 新增一個功能的步驟

1. 在 `types.ts` 加上資料格式。
2. 在自己的 `api` 檔案加上 API 路徑。
3. 在自己的 `service` 檔案呼叫 API，並用 `toResult` 包起來。
4. 在 `components` 建立彈窗，外框使用 `BaseDialog`。
5. 在 `DocumentTable.vue` 的 `buttons` 加上按鈕，再到 `DocumentsPage.vue` 放入彈窗。

## 6. 串接後端時要確認

後端目前只有「登入身分」與「上傳規則」可以正常使用，其他 API 會回傳 501，畫面顯示「此功能尚未開放」。

| 項目 | 說明 |
| --- | --- |
| 回應欄位 | 後端尚未定義的格式在 `types.ts` 標示「暫定」，後端完成後要比對欄位名稱 |
| 版本管理權限 | 只有主管可以使用，已和後端開發設定的 `DevGroups` 一致 |
| 刪除版本 | 送出 `documentId` 與 `versionNumber`，對應後端 `DeleteVersionRequest`；後端實作時只能刪除該版本 |
| 分享對象 | 沒有提供群組清單的 API，目前由使用者輸入群組編號 |
| 上傳限制 | 由後端 `FileRules` 提供，畫面會自動檢查並顯示 |
| 業務種類 | 目前沿用靜態頁的四種，正式清單待確認 |
| 沒有畫面的 API | 批次上傳結果、查詢案件關聯、新增案件關聯；兩版設計都沒有對應的畫面 |
| 沒有放入的畫面 | 靜態頁的「我建立的」「分享給我的」篩選，後端沒有對應的查詢條件；登入頁待正式登入方式確認 |
