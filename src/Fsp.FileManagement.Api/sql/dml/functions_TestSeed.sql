/*
functions_TestSeed.sql
登錄測試用「授權管理」的功能

<Process>
1. 將測試用的授權管理 API 新增至 FSP_CORE 功能清單。
2. 編號已存在時略過，可重複執行。
</Process>

只可在自己的測試資料庫執行，不可在跨組共用的 FSP_CORE 執行。
須先執行 functions_Seed.sql。

使用：由人員四在自己的測試資料庫手動執行；程式不會自動執行。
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
        (3402, 3010, N'api', N'查詢授權（測試）', 910), -- API，人員四負責
        (3403, 3010, N'api', N'新增授權（測試）', 920), -- API，人員四負責
        (3404, 3010, N'api', N'更新授權（測試）', 930) -- API，人員四負責
) AS src (id, parent_id, function_type, caption, sort_order) -- 將上面的資料命名為 src，並指定欄位名稱
WHERE NOT EXISTS -- 只新增還不存在的編號，因此可以重複執行
(
    SELECT 1 -- 只需要知道是否存在，不需要讀取欄位
    FROM [FSP_CORE].dbo.[functions] AS func -- 查詢目前的功能清單
    WHERE func.id = src.id -- 編號相同代表已經存在
);

-- 復原腳本（Rollback Script）：需要還原時，去掉以下各行開頭的註解符號再執行
-- DELETE FROM [FSP_CORE].dbo.[functions]
-- WHERE id IN (3402, 3403, 3404);
