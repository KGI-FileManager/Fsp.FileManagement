# 前端設計

[← 回到主目錄](README.md)

## 使用的工具

| 工具 | 用途 |
| --- | --- |
| Vue 3 | 把畫面拆成元件，資料改變時自動更新畫面 |
| TypeScript | 在編輯時就發現欄位名稱或型別錯誤 |
| Vuetify | 現成的按鈕、表格、彈窗，統一企業配色 |
| Vue Router | 網址與頁面的對應 |
| Pinia | 存放全站共用的資料，例如登入身分 |
| Axios | 呼叫 API |
| Vite | 開發網站，並轉送 `/api` 到後端 |

只使用 Vuetify，不加入 Tailwind，避免兩套樣式互相影響。

## 畫面由哪些元件組成

```text
AppLayout.vue                    標題列、選單、通知
└─ DocumentsPage.vue             文件管理中心
   ├─ DocumentSearchFilter.vue   查詢條件
   ├─ DocumentTable.vue          清單與按鈕
   ├─ UploadDialog.vue           上傳（人員一）
   ├─ VersionDialog.vue          版本管理（人員二）
   ├─ PreviewDialog.vue          預覽（人員三）
   └─ ShareDialog.vue            分享（人員三）
```

主頁面只決定「目前開啟哪個彈窗」。每個彈窗自己載入資料、處理錯誤，因此可以由不同人修改。

## 每一層的工作

```text
元件（.vue）  →  service  →  api  →  client.ts  →  後端
```

| 層 | 做什麼 | 例子 |
| --- | --- | --- |
| 元件 | 顯示與操作 | 按下「刪除」時開啟確認視窗 |
| service | 準備資料、整理結果 | 檢查檔案大小、轉換日期格式 |
| api | 記錄網址 | `/edit/documents/versions/delete` |
| `client.ts` | 送出請求、統一錯誤 | 加上追蹤碼、設定逾時 |

## 元件之間怎麼溝通

- **父層給子層：** 用 `props`。例如把選取的文件交給 `VersionDialog`。
- **子層通知父層：** 用 `emit`。例如刪除版本後送出 `changed`，主頁面重新查詢清單。

子元件不直接修改父層的資料，因此能看出資料是在哪裡改變的。

## 權限

```vue
<!-- 有「上傳」功能的人才看得到按鈕 -->
<v-btn v-if="session.can(functionIds.uploadDocuments)">上傳文件</v-btn>
```

`session` 在網站開啟時從 `GET /api/me` 取得功能編號。這是前端唯一的權限來源。

## 不同寬度的畫面

- 900 像素以上使用表格。
- 較窄時改成一份文件一張卡片，按鈕自動換行。

因此任何寬度都不需要左右捲動。長檔名會自動換行。

## 避免重複上傳

每次填寫的上傳內容都有一個 `Idempotency-Key`。網路中斷後重試，會使用同一個識別碼；內容改變才會換新的。後端可以用它判斷是不是同一次上傳。

## 模擬資料

`npm run dev:mock` 使用 `mock/mockApi.ts` 代替後端，包含四個測試帳號、文件、版本與分享。

修改功能編號或測試群組時，`mock/mockApi.ts` 與後端的 `DevGroups` 要一起修改。

## 前後端欄位要一致

`types.ts` 中標示「暫定」的格式，是後端還沒有定義的回應。後端完成後：

1. 比對欄位名稱。後端的 `DocumentId` 會自動轉成 `documentId`。
2. 名稱不同時，由兩邊討論後統一。
3. 移除「暫定」字樣。
