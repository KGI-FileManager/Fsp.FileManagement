/*
sd-api-401_GetUserFunctions.sql
取得員工可用的功能編號

<Process>
1. 由員工所屬群組取得群組功能。
2. 排除已停用的功能，並去除重複。
</Process>

使用：UserProfileRepository.FindAsync 的第三個查詢；結果用於判斷能否呼叫 API。
注意：功能編號須與 FunctionIds.cs 一致；參數為 @user_id。
*/

SELECT DISTINCT -- 查詢並去除重複，因為不同群組可能有相同功能
    func.id AS function_id -- 功能編號
FROM [FSP_CORE].dbo.[group_user] AS member -- 群組成員資料表
INNER JOIN [FSP_CORE].dbo.[group_functions] AS grpfunc -- 連接群組擁有的功能
    ON grpfunc.group_number = member.group_number -- 以群組編號連接
INNER JOIN [FSP_CORE].dbo.[functions] AS func -- 連接功能清單
    ON func.id = grpfunc.function_id -- 以功能編號連接
WHERE member.group_user_id = @user_id -- 只查詢指定的員工
    AND func.enabled = 1; -- 只取啟用中的功能
