/*
functions_Seed.sql
登錄檔案管理平台的功能清單

<Process>
1. 將頁面、選單與 API 新增至 FSP_CORE 功能清單。
2. 編號已存在時略過，可重複執行。
</Process>

編號為暫定值。FSP_CORE 為共用資料庫，執行前須先與負責人確認編號沒有重複。
前端按鈕直接使用對應 API 的編號，因此不另外登錄按鈕；看得到按鈕的人就一定能呼叫該 API。

使用：由負責人以 SSMS 手動執行一次；程式不會自動執行，發佈時也不會包含本檔。
*/

INSERT INTO [FSP_CORE].dbo.[functions] -- 寫入功能清單資料表
    (id, parent_id, function_type, caption, sort_order, enabled) -- 要寫入的欄位
SELECT -- 查詢以下欄位
    src.id, -- 功能編號
    src.parent_id, -- 上層功能的編號
    src.function_type, -- 類型：page 頁面、menu 選單、api 介面
    src.caption, -- 顯示名稱
    src.sort_order, -- 顯示順序
    1 -- 一律設為啟用
FROM -- 資料來源
(
    VALUES -- 要登錄的功能，每列一筆
        (3000, 0, N'page', N'檔案管理', 10), -- 頁面
        (3010, 3000, N'menu', N'文件管理中心', 10), -- 選單
        (3101, 3010, N'api', N'多檔上傳', 10), -- API，人員一負責
        (3102, 3010, N'api', N'取得上傳規則', 20), -- API，人員一負責
        (3103, 3010, N'api', N'查詢批次上傳結果', 30), -- API，人員一負責
        (3104, 3010, N'api', N'查詢案件關聯', 40), -- API，人員一負責
        (3105, 3010, N'api', N'新增案件關聯', 50), -- API，人員一負責
        (3201, 3010, N'api', N'上傳新版本', 60), -- API，人員二負責
        (3202, 3010, N'api', N'查詢版本清單', 70), -- API，人員二負責
        (3203, 3010, N'api', N'下載歷史版本', 80), -- API，人員二負責
        (3204, 3010, N'api', N'刪除指定版本', 90), -- API，人員二負責
        (3301, 3010, N'api', N'查詢文件清單', 100), -- API，人員三負責
        (3302, 3010, N'api', N'預覽文件', 110), -- API，人員三負責
        (3303, 3010, N'api', N'下載文件', 120), -- API，人員三負責
        (3304, 3010, N'api', N'建立分享', 130), -- API，人員三負責
        (3305, 3010, N'api', N'查詢分享紀錄', 140), -- API，人員三負責
        (3306, 3010, N'api', N'撤銷分享', 150) -- API，人員三負責
) AS src (id, parent_id, function_type, caption, sort_order) -- 將上面的資料命名為 src，並指定欄位名稱
WHERE NOT EXISTS -- 只新增還不存在的編號，因此可以重複執行
(
    SELECT 1 -- 只需要知道是否存在，不需要讀取欄位
    FROM [FSP_CORE].dbo.[functions] AS func -- 查詢目前的功能清單
    WHERE func.id = src.id -- 編號相同代表已經存在
);

-- 復原腳本（Rollback Script）：需要還原時，去掉以下各行開頭的註解符號再執行
-- DELETE FROM [FSP_CORE].dbo.[functions]
-- WHERE id IN (3000, 3010, 3101, 3102, 3103, 3104, 3105, 3201, 3202, 3203, 3204,
--     3301, 3302, 3303, 3304, 3305, 3306);
