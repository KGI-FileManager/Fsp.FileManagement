# 部署

[← 回到主目錄](README.md)

「部署」是把程式放到正式的伺服器，讓使用者可以連線。這一頁說明流程與需要的設定。

## 上線前必須先完成

| 項目 | 原因 |
| --- | --- |
| 正式登入 | 目前只有不需要密碼的測試帳號，因此後端在非開發環境會**刻意無法啟動** |
| 各組員的 API | 未完成的 API 會回傳 501 |
| 功能清單與群組功能 | 需要在 FSP_CORE 登錄正式編號 |
| .NET 8 的支援問題 | .NET 8 已於 2026-11-10 結束支援，不再有安全更新。上線前請和主管確認是否接受，或安排升級到 .NET 10 |

正式登入完成後，修改 `Common/Extensions/SecurityServiceExtensions.cs`，登入後要產生相同名稱的 Claim，見 `AppClaimTypes.cs`。若使用 Cookie 登入，所有 POST 都要加上防偽權杖。

## 開發環境與正式環境的差異

| | 開發 | 正式 |
| --- | --- | --- |
| 前端 | Vite 即時轉換 | 先建置成一般網頁檔案 |
| `/api` 的轉送 | Vite | Nginx 或 IIS |
| 設定 | `appsettings…Development.json` | 環境變數 |
| 登入 | 測試帳號 | 公司的登入方式 |
| Swagger | 開啟 | 關閉 |

## 必要的環境變數

設定檔中的 `:` 在環境變數要寫成兩個底線 `__`。

| 環境變數 | 內容 |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Database__ConnectionString` | 資料庫連線字串 |
| `FileStorage__RootPath` | 檔案儲存位置，不可放在網站資料夾內 |

執行後端的帳號，要有檔案儲存位置的讀寫權限。

## 方式一：IIS

```powershell
# 建置後端
dotnet publish src/Fsp.FileManagement.Api -c Release -o publish/api

# 建置前端，結果在 dist 資料夾
cd src/Fsp.FileManagement.Client
npm install
npm run build
```

1. 伺服器安裝 .NET 8 的 ASP.NET Core Hosting Bundle，以及 IIS 的 URL Rewrite 與 ARR。
2. 建立後端站台，指向 `publish/api`，並設定環境變數。只讓內部連線。
3. 建立前端站台，指向 `dist` 的內容。
4. 前端站台設定兩條規則：`/api/` 開頭的請求轉送到後端；其他找不到檔案的網址回傳 `index.html`。
5. 開啟網站，確認可以登入並顯示清單。

前後端使用同一個網址，因此不需要另外設定 CORS。

## 方式二：Docker

```powershell
# 都在專案根目錄執行；前端需要先執行過 npm install，產生 package-lock.json
docker build -f src/Fsp.FileManagement.Api/Dockerfile -t fsp-file-api .
docker build -f src/Fsp.FileManagement.Client/Dockerfile -t fsp-file-client .
```

- `nginx.conf` 會把 `/api/` 轉送到名稱為 `api` 的容器，因此後端容器在同一個網路中的名稱必須是 `api`。
- 檔案儲存位置要掛載到容器外，否則容器重建後檔案會消失。
- 後端容器以一般帳號執行，掛載的資料夾要允許它寫入。

## 調整上傳大小

請求會經過三個位置，外層要比業務規則寬鬆，使用者才會看到清楚的訊息。

| 位置 | 目前 | 調整方式 |
| --- | --- | --- |
| Nginx | 12 MB | `nginx.conf` 的 `client_max_body_size` |
| IIS | 預設約 28 MB | 超過時調整 `maxAllowedContentLength` |
| .NET | 總容量加 1 MB | 自動依設定計算 |
| 業務規則 | 合計 10 MB | `FileRules` |

## 上線後檢查

- [ ] 使用者可以登入，姓名與部門正確
- [ ] 經辦看不到「版本」，主管看得到
- [ ] 可以上傳並下載相同的檔案
- [ ] 其他部門看不到未分享的文件
- [ ] `/swagger` 與 `/api/dev/login/staff01` 無法使用
- [ ] 日誌有寫入，而且沒有密碼或個人資料
- [ ] 資料庫與檔案資料夾都有備份，兩者的時間要接近
