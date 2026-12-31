# 測試案例索引

| 測試類別 | 驗證內容 |
| :--- | :--- |
| `Unit/Services/UploadServiceTests` | 上傳規則、未選取檔案、欄位檢核、文件權限不足 |
| `Unit/Services/UserPermissionServiceTests` | 在職（取得群組功能）、不存在、已離職帳號 |
| `Unit/Services/DocumentAccessServiceTests` | 同部門、群組分享、再分享範圍、刪除版本的功能權限、文件不存在 |
| `Unit/Validators/UploadDocumentsRequestValidatorTests` | 單批筆數與總容量，含剛好等於上限 |
| `Unit/Files/FileValidatorTests` | 副檔名、大小、實際內容 |
| `Unit/Files/LocalFileStorageTests` | 存取、不覆蓋、路徑防護 |
| `Architecture/AreaBoundaryTests` | Area 不互相使用、Common 不依賴 Area、每支 API 都有功能編號、禁用 EF／Dapper、API 路徑符合規格、Controller 標示 Area |
| `Architecture/SqlFileTests` | SQL 檔頭註解與禁用語法 |

新增 Service 時，至少補一個成功情境與兩個失敗或異常情境。
