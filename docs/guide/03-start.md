# 安裝與啟動

[← 回到主目錄](README.md)

## 一、每位組員的電腦

| 項目 | 用途 | 為什麼需要 | 沒有會怎樣 |
| :--- | :--- | :--- | :--- |
| .NET 8 SDK（`8.0.x`） | 編譯與執行後端 | 需求指定 .NET 8，`global.json` 已鎖定；電腦只有 .NET 10 也不行 | 出現「找不到相容的 .NET SDK」，無法建置 |
| Visual Studio 工作負載「ASP.NET 與網頁程式開發」 | 網站專案範本、偵錯 | 後端是網站專案 | 可改用指令執行，但 VS 無法偵錯 |
| Node.js 24 LTS | 執行 Vite、安裝 Vue 等套件 | 瀏覽器看不懂 `.vue` 與 TypeScript，須先轉換 | 前端無法啟動 |
| Visual Studio 工作負載「Node.js 開發」 | 在 VS 顯示、啟動前端專案 | 前端是 `.esproj` 專案 | VS 若無法載入前端，可改用終端機或 VS Code |
| Git | 分支與版本控制 | 以 GitHub 分支協作 | 無法提交 |

Visual Studio 需要 2022 17.8 以上。以 `dotnet --list-sdks` 確認清單中有 `8.0` 開頭的版本，以 `node --version` 確認 Node.js。.NET 8 可以和 .NET 10 同時安裝，不必移除。

.NET 8 已於 2026 年 11 月 10 日結束支援，不再提供安全更新。Visual Studio 安裝程式可能標示為「不再支援」，也可從 https://dotnet.microsoft.com/download/dotnet/8.0 下載。

## 二、第一次開啟專案

| 動作 | 用途 | 原因 |
| :--- | :--- | :--- |
| 在 `src/Fsp.FileManagement.Client` 執行 `npm install` | 下載前端套件 | `node_modules` 不進版控，每台電腦都要做；`package.json` 有變動時再做一次。以 VS 建置方案時會自動執行 |
| 以 VS 開啟 `Fsp.FileManagement.sln` | 載入前後端與測試 | .NET 8 的指令工具不支援舊版使用的 `.slnx` |
| VS 工具列的啟動設定選「前端＋後端」 | 按一次 F5 同時啟動兩個專案 | 前後端是兩個程式，只開前端會讀不到資料 |

若工具列沒有「前端＋後端」：方案按右鍵 → 設定啟始專案 → 多個啟始專案，將 Api 與 Client 都設為「啟動」。

NuGet 套件會在建置時自動還原，不需手動安裝。

## 三、啟動

### 方式一：Visual Studio

1. 開啟 `Fsp.FileManagement.sln`。
2. 啟動設定選「前端＋後端」，按 F5。
3. 瀏覽器開啟 `http://localhost:5173`，看到「文件管理中心」就代表成功。

後端的 API 大部分尚未完成，因此連接真正的後端時，文件清單會顯示「此功能尚未開放」。要操作完整畫面，請用方式三。

### 方式二：兩個終端機

```powershell
# 第一個終端機：後端
dotnet run --project src/Fsp.FileManagement.Api
```

```powershell
# 第二個終端機：前端
cd src/Fsp.FileManagement.Client
npm install
npm run dev
```

兩個終端機都要保持開啟。

### 方式三：只測試畫面，不需要後端

```powershell
cd src/Fsp.FileManagement.Client
npm install
npm run dev:mock
```

所有功能都能用假資料操作。資料只存在記憶體，重新啟動就會恢復。

### 常用網址

| 網址 | 用途 |
| --- | --- |
| `http://localhost:5173` | 網站 |
| `http://localhost:5090/swagger` | 測試 API |
| `http://localhost:5173/dev-identity` | 查看目前權限、切換帳號 |

### 測試帳號

| 帳號 | 身分 |
| --- | --- |
| `staff01` | 甲部經辦（預設） |
| `manager01` | 甲部主管 |
| `staff02` | 乙部經辦，用來測試跨部門 |
| `manager02` | 乙部主管 |

在「測試身分」頁切換，或開啟 `http://localhost:5173/api/dev/login/manager01`。不需要密碼，只在開發環境有效。

## 四、做到相關功能時才需要

| 項目 | 用途 | 時機與原因 |
| :--- | :--- | :--- |
| SQL Server（LocalDB、Developer 版或共用主機）與 SSMS | 存放文件資料、執行建表 SQL | 開始寫 Repository 時；目前的測試帳號與上傳規則不需要資料庫 |
| 環境變數 `Database__ConnectionString` | 指定自己的資料庫連線 | 連線不是 LocalDB 或含密碼時；密碼不可寫進檔案 |
| 執行 `Api/sql/dml/functions_Seed.sql` | 將本系統的功能登錄到 FSP_CORE | 接資料庫權限前；FSP_CORE 為共用，須先確認編號不重複 |
| 執行 `Api/sql/dml/functions_TestSeed.sql` | 登錄測試用的授權 API | 人員四測試時；只可在自己的測試資料庫執行 |
| 在 `group_functions` 設定各群組的功能 | 決定主管、經辦能用什麼 | 執行上一項之後 |
| `Permission:UseDatabase` 改為 `true` | 身分與權限改讀 FSP_CORE | 上面兩項完成之後 |
| `npx playwright install chromium` | 下載測試用瀏覽器 | 要在本機執行前端測試時 |
| 反向代理（Nginx 或 IIS 的 URL Rewrite＋ARR） | 部署時將 `/api` 轉送到後端 | 上線時才需要；開發時由 Vite 代勞。Nginx 範例見 `Client/nginx.conf` |

## 五、GitHub（管理者做一次）

| 設定 | 位置 | 原因 |
| :--- | :--- | :--- |
| 邀請組員 | Settings → Collaborators | 組員才能推送分支 |
| `main` 規則：須經 PR、一人核准、CI 通過 | Settings → Rules → Rulesets | 避免直接推送弄壞主線。私人 repo 需付費方案 |
| 必要檢查選 `backend`、`frontend` | 同一條規則內 | CI 至少跑過一次後才會出現在選單 |
| 填寫 `.github/CODEOWNERS` | 檔案內 | 動到某個 Area 時自動請負責人審查 |

## 六、出錯時怎麼辦

| 狀況 | 原因 | 處理方式 |
| --- | --- | --- |
| 找不到相容的 .NET SDK | 沒有 .NET 8 SDK | 安裝 .NET 8 SDK，只有 .NET 10 不能使用 |
| Visual Studio 無法載入前端專案 | 缺少 Node.js 工作負載 | 加裝「Node.js 開發」，或改用終端機 |
| 「服務暫時無法使用」 | 後端沒有啟動 | 啟動後端，或改用 `npm run dev:mock` |
| 「此功能尚未開放」（501） | 這支 API 還沒有實作 | 由負責的組員完成 |
| 401 | 沒有登入，或 Cookie 中的帳號不存在 | 到「測試身分」頁重新選擇帳號 |
| 403 | 沒有功能權限，或沒有這份文件的權限 | 切換帳號；確認 `DevGroups` 是否有這個功能編號 |
| 網站啟動時出現「缺少組態」 | 設定檔缺少必要的內容 | 依訊息補上設定，或確認環境是 Development |
| 「尚未設定正式登入機制」 | 不是開發環境 | 這是刻意的保護，見[部署](15-deploy.md) |
| 連接埠已被占用 | 前一次的程式還在執行 | 關閉其他使用 5173 或 5090 的程式 |
| Unable to resolve service | 新的 Service 或 Repository 沒有註冊 | 在自己 Area 的 `Extensions` 加一行 `AddScoped` |
| 找不到 `.sql` 檔案 | 檔案不在規定的資料夾 | 放在 `Areas/自己的名稱/sql/`，並重新建置 |
| 修改 `.sql` 沒有效果 | 讀過的內容會留在記憶體 | 重新啟動後端 |
