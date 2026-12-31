/*
sd-api-401_GetUserGroups.sql
取得員工所屬群組

<Process>
1. 由群組成員查詢員工所屬群組的編號、名稱與所屬部門。
</Process>

使用：UserProfileRepository.FindAsync 的第二個查詢；群組編號用於判斷分享。
注意：欄位名稱須與程式中的 GetOrdinal 相同；參數為 @user_id。
*/

SELECT -- 查詢以下欄位
    grp.group_number, -- 群組編號
    grp.group_name, -- 群組名稱
    grp.group_department_id -- 群組所屬部門
FROM [FSP_CORE].dbo.[group_user] AS member -- 群組成員資料表
INNER JOIN [FSP_CORE].dbo.[groups] AS grp -- 連接群組資料
    ON grp.group_number = member.group_number -- 以群組編號連接
WHERE member.group_user_id = @user_id -- 只查詢指定的員工
ORDER BY grp.group_number; -- 依群組編號排序，讓每次結果順序相同
