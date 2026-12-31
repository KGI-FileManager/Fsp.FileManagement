# 每個檔案的用途

[← 回到主目錄](README.md)

這一頁列出專案中的所有檔案。內容和每個檔案開頭的說明相同，檔案開頭另外寫了運作方式與被誰使用。

只想找自己的部分時，直接看對應的 Area 即可。

## 專案根目錄

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Fsp.FileManagement.sln` | 方案檔，用 Visual Studio 開啟後會載入前端、後端與測試 | 由 Visual Studio 維護，不要手動修改 |
| `Fsp.FileManagement.slnLaunch` | 「前端＋後端」一起啟動的設定 | 格式不能寫註解；專案改名時要更新路徑 |
| `Directory.Build.props` | 所有 .NET 專案共用的設定，放在根目錄就會自動套用 | 要更換 .NET 版本時，修改這裡、global.json、Dockerfile 與 CI；net8.0 改成 net10.0 時套件也要一起確認 |
| `global.json` | 指定這個專案使用哪個版本的 .NET SDK | 只安裝 .NET 10 SDK 時會出現找不到 SDK 的錯誤，請安裝 .NET 8 SDK |
| `nuget.config` | 指定從哪裡下載 .NET 套件 | 公司有內部套件來源時，在 packageSources 加入一行 |
| `.editorconfig` | 統一全組的命名與排版，編輯器會自動套用並提醒不符合的地方 | 此格式不支援在設定值後方寫註解，因此說明寫在每一組設定的上方 |
| `.gitattributes` | 統一文字檔的換行格式 | 一般不需要修改 |
| `.gitignore` | 不要加入版本控制的項目 | 已經加入版本控制的檔案不會因此移除 |
| `.dockerignore` | 建立 Docker 映像檔時不要複製的項目 | 不影響 Git；Git 使用的是 .gitignore |
| `.github/CODEOWNERS` | 指定每個資料夾由誰審查 | 將 &lt;帳號> 換成 GitHub 帳號並移除行首的 # 後生效；後面的規則優先 |
| `.github/workflows/ci.yml` | GitHub 自動檢查：每次提出 Pull Request 時編譯並測試 | 不使用 GitHub 時可以忽略；更換 .NET 版本時要修改 dotnet-version |
| `.github/pull_request_template.md` | 建立 Pull Request 時自動帶入的檢查清單 | 規則改變時更新 |
| `README.md`、`CONTRIBUTING.md` | 專案簡介與開發流程 | 規則改變時更新 |

## 後端：根目錄與設定

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Dockerfile` | 把後端包裝成 Docker 映像檔 | 在專案根目錄執行 docker build -f src/Fsp.FileManagement.Api/Dockerfile .；不使用 Docker 時可以忽略 |
| `Fsp.FileManagement.Api.csproj` | 後端專案的設定：使用的套件，以及需要一起輸出的檔案 | 新增套件前先與全組確認；不可加入 Entity Framework 或 Dapper，架構測試會檢查 |
| `Program.cs` | 後端程式的起點。負責讀取設定、註冊所有服務，並決定每個請求要經過哪些步驟 | 屬於共用檔案，修改前先通知全組；更換權限系統時，只需要換掉 AddPermissionArea 那一行 |
| `Properties/launchSettings.json` | 在自己電腦啟動後端時的設定 | 修改連接埠時，前端 vite.config.ts 的轉送位置也要一起修改 |
| `config/appsettings.filemanagement.Development.json` | 開發環境的設定，包含測試帳號與測試群組 | 功能編號須與 FunctionIds.cs 一致；修改後要重新啟動後端 |
| `config/appsettings.filemanagement.json` | 後端的基礎設定，所有環境都會載入 | 密碼與正式連線字串不可寫在這裡，請使用環境變數，例如 Database__ConnectionString |
| `sql/dml/functions_Seed.sql` | 登錄檔案管理平台的功能清單 | 只可手動執行；執行前先確認編號沒有重複 |
| `sql/dml/functions_TestSeed.sql` | 登錄測試用「授權管理」的功能 | 只可在自己的測試資料庫執行，不可用於跨組共用的 FSP_CORE |

## 後端：Areas/Upload（人員一）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Abstractions/IUploadService.cs` | 上傳 Service 的介面，列出可以使用的方法 | 新增方法時，介面與實作要一起修改 |
| `Controllers/UploadController.cs` | 人員一的 API 入口，共五支：多檔上傳、上傳規則、批次結果、查詢與新增案件關聯 | 上傳規則已完成；多檔上傳與新增案件關聯已有檢核，其餘待實作。網址須與規格書一致，否則架構測試會失敗 |
| `Extensions/UploadServiceExtensions.cs` | 註冊人員一的 Service、Repository 與檢核器 | 新增 Service 或 Repository 後，要在這裡加一行，否則執行時會出現 Unable to resolve service |
| `Models/AddDocumentCaseRequest.cs` | 新增案件關聯時，前端送來的資料格式 | 欄位增減時，要同步調整檢核器與規格書 |
| `Models/UploadDocumentsRequest.cs` | 多檔上傳時，前端送來的資料格式 | 屬性名稱須與前端 FormData 的欄位名稱相同 |
| `Models/UploadRulesResponse.cs` | 回傳給前端的上傳規則格式 | 欄位增減時，前端型別要一起修改 |
| `Services/UploadService.cs` | 上傳的商業邏輯：提供上傳規則、檢核上傳內容、檢查文件權限 | 不可在這裡寫 SQL，讀寫資料庫要交給 Repository |
| `Validators/AddDocumentCaseRequestValidator.cs` | 檢核新增案件關聯的欄位：必填與長度 | 這裡只檢查格式；要查資料庫才知道的規則寫在 Service |
| `Validators/UploadDocumentsRequestValidator.cs` | 檢核整批上傳的檔案數與總容量 | 單檔的大小、類型與內容由 Common 的 FileValidator 檢查，不要重複寫 |

## 後端：Areas/Edit（人員二）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Controllers/EditController.cs` | 人員二的 API 入口，共四支：上傳新版本、版本清單、下載歷史版本、刪除指定版本 | 只有主管群組具有這四個功能。刪除只針對指定版本，不可刪除整份文件 |
| `Extensions/EditServiceExtensions.cs` | 註冊人員二的 Service、Repository 與檢核器 | 寫法參考 UploadServiceExtensions.cs |
| `Models/DeleteVersionRequest.cs` | 刪除指定版本時，前端送來的資料格式 | 實作時一定要使用 VersionNumber，否則可能誤刪整份文件 |
| `Models/UploadVersionRequest.cs` | 上傳新版本時，前端送來的資料格式 | 屬性名稱須與前端 FormData 的欄位名稱相同 |

## 後端：Areas/Share（人員三）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Controllers/ShareController.cs` | 人員三的 API 入口，共六支：查詢、預覽、下載、建立分享、分享紀錄、撤銷分享 | 預覽與下載回傳檔案，因此使用 IActionResult，不包成統一格式 |
| `Extensions/ShareServiceExtensions.cs` | 註冊人員三的 Service、Repository 與檢核器 | 寫法參考 UploadServiceExtensions.cs |
| `Models/CreateShareRequest.cs` | 建立分享時，前端送來的資料格式 | 建立前必須呼叫 EnsureCanShareAsync，避免授予超過自己的權限 |
| `Models/RevokeShareRequest.cs` | 撤銷分享時，前端送來的資料格式 | 撤銷是更新 is_deleted，不是刪除資料 |
| `Models/SearchDocumentsRequest.cs` | 查詢文件清單的條件與分頁 | 後端要限制每頁筆數上限，避免一次查詢過多資料 |

## 後端：Areas/Permission（人員四）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Abstractions/IUserProfileRepository.cs` | 讀取使用者資料的介面 | 由 PermissionServiceExtensions 決定使用哪一種 |
| `Configuration/PermissionOptions.cs` | 對應設定檔 Permission 節點的類別，包含測試群組與測試帳號 | 屬性名稱須與設定檔相同；測試帳號只在開發環境使用 |
| `Controllers/GrantsController.cs` | 測試用的群組授權 API：查詢、新增、更新群組的可用功能 | 只可連接自己的測試資料庫，不可修改跨組共用的 FSP_CORE |
| `Controllers/MeController.cs` | 取得目前登入者的身分、部門、群組與可用功能 | 登入後就能使用，因此不需要功能編號 |
| `Extensions/PermissionServiceExtensions.cs` | 註冊權限來源，並決定從資料庫或設定檔讀取 | 更換權限系統時，另寫一個註冊方法取代這一個 |
| `Filters/DevelopmentOnlyAttribute.cs` | 讓標示的 Controller 只能在開發環境使用 | 不可用來取代權限檢查，它只判斷環境 |
| `Models/MeResponse.cs` | GET /api/me 回傳給前端的格式 | 欄位增減時，前端的 Me 型別要一起修改 |
| `Models/UserProfile.cs` | 從資料來源讀出的使用者資料，比對外格式多了是否離職 | 對外格式請修改 UserPermission 或 MeResponse |
| `Repository/DevUserProfileRepository.cs` | 從設定檔讀取測試帳號與測試群組，不需要資料庫 | 測試帳號寫在 appsettings.filemanagement.Development.json |
| `Repository/UserProfileRepository.cs` | 從 FSP_CORE 讀取員工、群組與可用功能 | 只負責讀取資料，不判斷帳號能不能使用 |
| `Services/UserPermissionService.cs` | 提供使用者的身分與可用功能，並擋下不存在或已離職的帳號 | 日誌只記錄原因，不記錄個人資料 |
| `sql/sd-api-401_me/sd-api-401_GetUser.sql` | 取得員工基本資料與部門名稱 | 欄位名稱須與程式中的 GetOrdinal 相同；參數為 @user_id。 |
| `sql/sd-api-401_me/sd-api-401_GetUserFunctions.sql` | 取得員工可用的功能編號 | 功能編號須與 FunctionIds.cs 一致；參數為 @user_id。 |
| `sql/sd-api-401_me/sd-api-401_GetUserGroups.sql` | 取得員工所屬群組 | 欄位名稱須與程式中的 GetOrdinal 相同；參數為 @user_id。 |

## 後端：Common/Abstractions（共用介面）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `ICurrentUser.cs` | 目前登入者的介面：員工代號、部門、群組與功能 | 實作在 Common/Security/ClaimsCurrentUser.cs |
| `IDocumentAccessRepository.cs` | 讀取文件權限資料的介面 | 實作在 Common/Repository/DocumentAccessRepository.cs |
| `IDocumentAccessService.cs` | 文件權限的介面，同時定義操作種類與清單可見範圍 | 新增操作種類時，要同步修改 DocumentAccessService 的規則與測試 |
| `IFileStorage.cs` | 實體檔案的存取介面：儲存、開啟、刪除 | 軟刪除不可呼叫 Delete，只有上傳失敗要清除時才使用 |
| `IFileValidator.cs` | 單一檔案的檢核介面：副檔名、大小與實際內容 | 整批的檔案數與總容量由 UploadDocumentsRequestValidator 檢查 |
| `IRequestContext.cs` | 本次請求的追蹤碼與防重複識別碼 | 同一次操作重試時，前端會送出相同的 IdempotencyKey |
| `IUserPermissionProvider.cs` | 使用者權限的來源介面，是本系統與權限系統的唯一接點 | 更換權限系統時，新增一個實作並替換註冊 |

## 後端：Common/Configuration（設定類別）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `DatabaseOptions.cs` | 對應設定檔 Database 節點：資料庫連線字串 | 含密碼的連線字串要用環境變數提供，不可寫進檔案 |
| `DevAuthOptions.cs` | 對應設定檔 DevAuth 節點：預設的測試帳號 | 只在開發環境使用 |
| `FileRuleOptions.cs` | 對應設定檔 FileRules 節點：上傳限制 | 大小的單位是位元組；調整後 nginx.conf 或 IIS 的上限也要一起修改 |
| `FileStorageOptions.cs` | 對應設定檔 FileStorage 節點：檔案儲存位置 | 不可放在 wwwroot，否則任何人都能直接下載 |

## 後端：Common/Database（資料庫工具）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `ISqlConnectionFactory.cs` | 建立資料庫連線的介面 | 呼叫端要用 await using，確保連線會關閉 |
| `ISqlFileReader.cs` | 讀取 .sql 檔案的介面 | 路徑必須是程式內的固定值，不可使用使用者輸入 |
| `SqlConnectionFactory.cs` | 建立並開啟 SQL Server 連線 | 跨資料庫查詢使用三段式名稱，因此只需要一條連線 |
| `SqlFileReader.cs` | 讀取 .sql 檔案，並把讀過的內容留在記憶體 | 執行中修改 .sql 不會生效，要重新啟動後端 |

## 後端：Common/Extensions（註冊方法）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `CommonServiceExtensions.cs` | 註冊共用設定與工具：資料庫、檔案儲存、檔案檢核 | 新增共用工具時在這裡註冊，修改前先通知全組 |
| `SecurityServiceExtensions.cs` | 註冊登入方式、功能權限檢查與文件權限檢查 | 完成正式登入時修改這個檔案，並產生相同的 Claim |
| `ValidatorExtensions.cs` | 執行輸入檢核，不通過時擲回統一格式的錯誤 | Service 只需要呼叫 EnsureValidAsync，不必自己處理錯誤清單 |
| `WebServiceExtensions.cs` | 註冊 Controller 與統一的回應、錯誤處理 | 所有 API 的回應格式都由這裡統一，各組員不需要自行處理 |

## 後端：Common/Files（檔案工具）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `FileValidator.cs` | 檢查單一檔案的副檔名、大小與實際內容 | 允許新的副檔名時，除了設定檔，也要在這裡加上檔案開頭的內容 |
| `LocalFileStorage.cs` | 把檔案儲存到本機資料夾或檔案伺服器 | Resolve 方法負責防止存取根目錄以外的檔案，不可移除 |

## 後端：Common/Filters（篩選器）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `TraceIdResultFilter.cs` | 在回應送出前，自動填入追蹤碼 | 下載檔案不是統一格式，因此不會處理 |

## 後端：Common/Middlewares（中介軟體）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `ApiExceptionHandler.cs` | 集中處理所有例外，轉成統一的錯誤格式 | 各組員不需要在 Controller 寫 try／catch，直接擲回 AppException 即可 |
| `RequestContext.cs` | 存放本次請求的追蹤碼與防重複識別碼 | Service 不可直接使用這個類別，應使用介面 |
| `RequestContextMiddleware.cs` | 讀取或產生追蹤碼與防重複識別碼 | 會檢查標頭格式，避免有人送入偽造的日誌內容 |

## 後端：Common/Models（資料格式）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `ApiResponse.cs` | 所有 API 的統一回應格式，以及建立回應的方法 | 修改欄位會影響整個前端，須先通知全組 |
| `AppException.cs` | 預期內的業務錯誤，例如沒有權限、查無資料 | 訊息會顯示給使用者，不可包含內部細節或個人資料 |
| `DocumentAccessFacts.cs` | 判斷文件權限需要的資料：擁有者、部門與有效分享 | 規則需要新資料時，SQL、Repository 與這裡要一起修改 |
| `EffectiveShare.cs` | 一筆有效分享的內容：預覽、下載與期限 | ExpiresAt 為 null 代表不限期，不是已到期 |
| `ErrorCodes.cs` | 集中定義錯誤代碼 | 新增代碼時，前端的訊息對照表要一起新增 |
| `UserGroup.cs` | 使用者所屬群組的資料格式 | 不可用群組名稱判斷權限 |
| `UserPermission.cs` | 使用者的身分與可用功能 | 更換權限系統時，新系統的資料要轉成這個格式 |

## 後端：Common/Repository（資料存取）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `DocumentAccessRepository.cs` | 從資料庫讀取文件的擁有者、部門與有效分享 | 只讀取資料，不判斷能不能存取 |

## 後端：Common/Security（登入與權限）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `AppClaimTypes.cs` | 定義登入身分中使用的名稱：部門、群組、功能 | 更換登入方式時，只要產生相同名稱的 Claim，其他程式就不用修改 |
| `ClaimsCurrentUser.cs` | 從登入身分取得員工代號、部門、群組與功能 | 缺少必要資料時會擲回錯誤，不會以空白繼續執行 |
| `DevAuthHandler.cs` | 開發環境的測試登入：依 Cookie 決定目前是哪個帳號 | 不檢查密碼，絕對不可用於正式環境 |
| `FunctionIds.cs` | 集中定義每支 API 的功能編號 | 目前是暫定編號。修改時，前端 functionIds.ts、functions_Seed.sql 與 DevGroups 要一起修改 |
| `RequireFunctionAttribute.cs` | 讓 API 可以標示「需要哪個功能」 | 只檢查功能權限；能不能碰某份文件，由 IDocumentAccessService 檢查 |
| `RequireFunctionHandler.cs` | 檢查登入者是否具有 API 要求的功能 | 沒有呼叫 Succeed 就代表不通過，會自動回傳 403 |

## 後端：Common/Services（權限規則）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `DocumentAccessService.cs` | 文件權限的核心規則，決定誰可以查看、預覽、下載、分享、改版或刪除 | 規則修改後，清單查詢的 SQL 條件與單元測試也要同步修改，否則清單和單筆結果會不一致 |

## 後端：Common/sql（共用 SQL）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `document-access/document-access_GetFacts.sql` | 取得判斷文件權限所需的資料（共用權限驗證使用） | 判斷規則在 DocumentAccessService，本檔只提供資料；參數為 @document_id 與 @group_numbers。 |

## 後端測試

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `Architecture/AreaBoundaryTests.cs` | 自動檢查專案架構有沒有被破壞 | 新增或修改 API 網址時，要同步更新 expected 清單 |
| `Architecture/SqlFileTests.cs` | 自動檢查所有 .sql 檔是否符合規範 | 規範新增禁用語法時，在 forbidden 加入 |
| `Fsp.FileManagement.Tests.csproj` | 測試專案的設定：測試套件與被測試的專案 | 只有測試會用到的套件放在這裡，不要加到後端專案 |
| `Unit/Files/FileValidatorTests.cs` | 測試單一檔案的檢核規則 | 允許新的檔案類型時，要新增對應的測試資料 |
| `Unit/Files/LocalFileStorageTests.cs` | 測試檔案儲存、讀取與路徑安全 | 不會碰到專案的 App_Data |
| `Unit/Services/DocumentAccessServiceTests.cs` | 測試文件權限規則，涵蓋同部門、分享、再分享、刪除與文件不存在 | 修改權限規則前先修改測試，可以確認影響範圍 |
| `Unit/Services/UploadServiceTests.cs` | 測試上傳 Service：規則、欄位檢核與權限不足 | Service 的建構子新增參數時，CreateService 要一起修改 |
| `Unit/Services/UserPermissionServiceTests.cs` | 測試使用者權限：在職、不存在與已離職 | 更換權限來源時，新的實作也要有相同情境的測試 |
| `Unit/Validators/UploadDocumentsRequestValidatorTests.cs` | 測試整批上傳的檔案數與總容量 | 上限改變時不需要修改，因為測試使用自己的設定 |

## 前端：根目錄

`package.json` 記錄指令與套件版本，格式不能寫註解，各項用途請看[前端設計](13-frontend.md)與 Client 資料夾的 `README.md`。

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `.env` | 設定前端呼叫 API 的開頭路徑。不同環境可以用不同的 .env 檔覆寫；這裡不可以放密碼。 | 不可放密碼，因為內容會出現在瀏覽器 |
| `.gitignore` | 列出不需要放進 Git 的檔案。 | 已經加入版本控制的檔案不會因此移除 |
| `.vscode/launch.json` | 設定按 F5 時要開啟哪個瀏覽器進行偵錯。請先執行 npm run dev。 | 不影響網站功能 |
| `Dockerfile` | 把前端打包成 Docker 映像檔，部署時使用，本機開發不會用到。 | 需要 package-lock.json，因此部署前要先執行過 npm install 並提交這個檔案 |
| `Fsp.FileManagement.Client.esproj` | 讓 Visual Studio 能顯示並啟動前端。只用 VS Code 開發時不會用到。 | 需要安裝 Visual Studio 的 Node.js 開發工作負載 |
| `index.html` | 整個網站唯一的 HTML。瀏覽器先載入這個檔案，再由 main.ts 把 Vue 畫面放進來。 | 一般不需要修改；網站標題在這裡設定 |
| `mock/mockApi.ts` | 模擬後端的資料與規則。不依賴 Vite 或 Node.js，因此開發網站與單一 HTML 版都能使用。 | 不是正式後端；這裡通過不代表後端已完成 |
| `mock/mockServer.ts` | 把模擬後端接到 Vite 開發伺服器。執行 npm run dev:mock 時使用；資料與規則寫在 mockApi.ts。 | npm run dev 與正式建置都不會使用 |
| `nginx.conf` | 正式環境使用 Docker 部署時，設定 Nginx 如何提供網頁並轉送 API。本機開發不會用到。 | 調整上傳容量時，client_max_body_size 要一起修改 |
| `playwright.config.ts` | 設定 Playwright（自動操作瀏覽器的測試工具）。執行 npm run test 時會使用。 | 第一次執行前，要先執行 npx playwright install chromium |
| `tests/e2e/documents.spec.ts` | 文件管理中心的自動測試。模擬使用者操作，確認畫面與送出的內容正確。 | 修改畫面文字時，測試中尋找的文字也要一起修改 |
| `tests/e2e/mockApi.ts` | 測試用的假後端。測試時不需要啟動真正的後端，由這裡回傳固定資料。 | 與 mock 資料夾用途不同：這裡的資料固定，只用於自動測試 |
| `tsconfig.json` | 設定 TypeScript 的檢查規則。執行 npm run type-check 時會使用。 | @ 的位置須與 vite.config.ts 相同 |
| `vite.config.ts` | 設定 Vite（開發伺服器與建置工具），包含網址、路徑縮寫、API 轉送與模擬模式。 | 後端連接埠改變時，要修改轉送位置 |

## 前端：共用部分

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `api/apiError.ts` | 把 Axios 的錯誤整理成固定格式，其他程式不需要認識 Axios。 | 頁面不可直接解讀 HTTP 狀態碼 |
| `api/client.ts` | 全站唯一的 Axios 設定，所有 API 都由這裡送出。頁面不可直接使用，須經過 service 與 api。 | 這裡會影響所有 API，修改前先通知全組 |
| `api/toResult.ts` | 讓 service 用同一種方式處理成功與失敗，不必在每個方法重複寫 try / catch。 | 新增 service 方法時，一律使用這個方法包起來 |
| `api/types.ts` | 定義後端統一的回應格式，須與後端 Common/Models/ApiResponse.cs 一致。 | 後端 ApiResponse.cs 修改時要同步調整 |
| `components/ui/AlertMessage.vue` | 需要使用者閱讀的訊息，例如載入失敗。短暫的通知請改用 snackbar。 | 需要使用者處理的錯誤使用這個；「已完成」這類通知使用 snackbar |
| `components/ui/BaseDialog.vue` | 所有彈窗共用的外框，統一標題、關閉按鈕與寬度。內容由使用它的元件提供。 | 只放外觀，不可加入任何業務邏輯 |
| `components/ui/ConfirmDialog.vue` | 執行重要操作前的確認視窗，例如刪除版本、撤銷分享。 | 無法復原的操作都要使用，並說明會造成什麼結果 |
| `components/ui/LoadingIndicator.vue` | 等待 API 回應時顯示的轉圈圖示。只有畫面，沒有程式邏輯。 | 沒有參數，直接放入即可 |
| `components/ui/SnackbarAlert.vue` | 在畫面下方顯示短暫通知。只在 AppLayout 放一次，其他頁面呼叫 useSnackbarStore().show() 即可。 | 重要錯誤不可只用通知，因為它會自動消失 |
| `constants/alertMessages.ts` | 集中管理錯誤訊息的文字，把後端的錯誤代碼轉成使用者看得懂的中文。 | 後端 ErrorCodes.cs 新增代碼時要一起新增 |
| `constants/businessTypes.ts` | 業務種類的選項，查詢與上傳共用。目前沿用靜態頁的四種，正式清單待業務單位確認。 | 之後若由後端提供清單，改成呼叫 API |
| `constants/functionIds.ts` | 集中管理功能編號。畫面用這些編號決定要不要顯示頁面與按鈕。 | 隱藏按鈕只是畫面效果，真正的檢查在後端 |
| `layouts/AppLayout.vue` | 全站的外框，包含上方標題列、選單與通知。會先載入登入身分，再顯示頁面。 | 新增選單時修改 routes.ts，不需要修改這裡 |
| `main.ts` | 前端程式的起點。載入樣式與套件，再把畫面放進 index.html。 | 新增全站套件時才需要修改 |
| `plugins/vuetify.ts` | Vuetify 的元件、圖示與企業配色設定。配色沿用公司規範提供的檔案，不可自行修改顏色。 | 顏色在畫面中使用 primary、error 等名稱，不要直接寫色碼 |
| `router/index.ts` | 設定網址與頁面的對應。會自動收集各模組的 routes.ts，新增頁面時不需要修改這個檔案。 | 只要依規則建立 routes.ts，網址就會自動加入 |
| `store/session.ts` | 存放目前登入的人與可用功能（人員四負責）。 | 一律使用功能編號，不可判斷「是不是主管」 |
| `store/snackbar.ts` | 存放全站的短暫通知，例如「上傳完成」。任何頁面都能呼叫 show 顯示通知。 | 一次只會顯示一則 |
| `types/result.ts` | 定義 service 回傳給頁面的格式。頁面只看 ok，不需要認識 HTTP 狀態碼。 | 一般不需要修改 |
| `types/router.d.ts` | 告訴 TypeScript，每個頁面可以附加哪些資訊（routes.ts 裡的 meta）。 | 只有型別，不會產生任何程式 |
| `utils/dateUtils.ts` | 處理日期顯示的共用小工具。 | 後端回傳台北時間，因此不需要換算 |
| `utils/fileUtils.ts` | 處理檔案的共用小工具，不包含任何業務規則。 | 上傳限制等規則寫在 uploadService.ts |

## 前端：documents 模組

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `api/editApi.ts` | 版本與刪除相關的 API 路徑（人員二）。只負責呼叫，不處理畫面與錯誤訊息。 | 路徑須與後端 EditController.cs 一致 |
| `api/shareApi.ts` | 查詢、預覽、下載與分享相關的 API 路徑（人員三）。只負責呼叫，不處理畫面與錯誤訊息。 | 路徑須與後端 ShareController.cs 一致 |
| `api/uploadApi.ts` | 上傳相關的 API 路徑（人員一）。只負責呼叫，不處理畫面與錯誤訊息。 | 路徑須與後端 UploadController.cs 一致 |
| `components/DocumentSearchFilter.vue` | 文件的查詢條件（人員三）。按下查詢後，把條件交給 DocumentsPage 處理。 | 新增條件時，types.ts、shareService.ts 與後端 SearchDocumentsRequest 要一起修改 |
| `components/DocumentTable.vue` | 文件清單（人員三）。只負責顯示資料與按鈕，按下後通知 DocumentsPage 處理。 | 新增按鈕時，在 buttons 加一筆，再由 DocumentsPage 處理 |
| `components/PreviewDialog.vue` | 預覽文件的彈窗（人員三）。瀏覽器只能直接顯示 PDF 與圖片，其他類型會提示使用者下載。 | 關閉時要釋放暫時網址，避免占用記憶體 |
| `components/ShareDialog.vue` | 分享文件的彈窗（人員三），可以分享給群組、查看分享紀錄與撤銷分享。 | 能分享多少權限由後端判斷，畫面不可自行放寬 |
| `components/UploadDialog.vue` | 上傳文件的彈窗（人員一）。開啟時先取得上傳規則，再讓使用者填寫並上傳。 | 前端檢查只是提早提醒，後端仍會再檢查一次 |
| `components/VersionDialog.vue` | 版本管理的彈窗（人員二），可以查看版本、下載、刪除指定版本與上傳新版本。 | 刪除只針對選取的版本；刪除最後一個版本時，整份文件會一起移除 |
| `pages/DocumentsPage.vue` | 文件管理中心的主頁面（人員三維護）。只負責查詢清單、決定開啟哪個彈窗，各功能的細節寫在自己的元件裡。 | 不要在這裡加入單一功能的細節，避免四個人同時修改同一個檔案 |
| `routes.ts` | 設定文件管理中心的網址與權限，router/index.ts 會自動讀取。 | 功能編號一律使用 functionIds，不可直接寫數字 |
| `services/editService.ts` | 版本與刪除的前端邏輯（人員二），包含組成表單、整理日期與處理結果。 | 不可在這裡操作畫面，例如開啟通知 |
| `services/shareService.ts` | 查詢、預覽、下載與分享的前端邏輯（人員三），包含整理查詢條件、日期與處理結果。 | 不可在這裡操作畫面，例如開啟通知 |
| `services/uploadService.ts` | 上傳的前端邏輯（人員一），包含檢查檔案、組成表單與處理結果。 | 不可在這裡操作畫面，例如開啟通知 |
| `types.ts` | 文件管理中心使用的所有資料格式。 | 共用檔案，修改前先告知其他人 |

## 前端：permission 模組（人員四）

| 檔案 | 用途 | 修改時注意 |
| --- | --- | --- |
| `pages/DevIdentityPage.vue` | 開發時查看目前權限並切換測試帳號（人員四）。正式環境不會載入。 | 不可用於正式環境 |
| `routes.ts` | 設定測試身分頁的網址（人員四）。只在開發環境載入，正式建置時不會出現。 | 不可移除開發環境的判斷 |
