/*
document-access_GetFacts.sql
取得判斷文件權限所需的資料（共用權限驗證使用）

<Process>
1. 查詢未刪除的文件；識別碼格式不符時查無資料。
2. 帶出分享給指定群組，且未撤銷、未逾期的分享，一筆分享一列。
</Process>

document_share.recipient_id 存放群組編號（groups.group_number）。
@group_numbers 為以逗號分隔的群組編號；規範禁用 Table-Valued Function，因此不使用 STRING_SPLIT。
識別碼型別與分享欄位只在本檔處理；資料表調整時修改本檔即可。

使用：DocumentAccessRepository.FindAsync。
注意：判斷規則在 DocumentAccessService，本檔只提供資料；參數為 @document_id 與 @group_numbers。
*/

SELECT -- 查詢以下欄位
    doc.owner_id, -- 文件擁有者
    doc.department_id, -- 文件所屬部門
    share.recipient_id, -- 被分享的群組編號
    share.can_preview, -- 是否可以預覽
    share.can_download, -- 是否可以下載
    share.expires_at -- 分享到期時間；空值代表不限期
FROM [FSP_FILE_MANAGEMENT].dbo.[document] AS doc -- 文件主檔
LEFT JOIN [FSP_FILE_MANAGEMENT].dbo.[document_share] AS share -- 連接分享紀錄；沒有分享時仍保留文件
    ON share.document_id = doc.row_sequence -- 以文件識別碼連接
    AND CHARINDEX(N',' + share.recipient_id + N',', N',' + @group_numbers + N',') > 0 -- 只取分享給自己群組的紀錄；前後加逗號避免 1 誤配到 11
    AND share.is_deleted = 0 -- 排除已撤銷的分享
    AND (share.expires_at IS NULL OR share.expires_at > GETDATE()) -- 排除已到期的分享
WHERE doc.row_sequence = TRY_CONVERT(uniqueidentifier, @document_id) -- 指定的文件；格式錯誤時視為查無資料
    AND doc.is_deleted = 0; -- 排除已刪除的文件
