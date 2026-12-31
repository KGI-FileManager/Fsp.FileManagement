/*
sd-api-401_GetUser.sql
取得員工基本資料與部門名稱

<Process>
1. 依員工代號查詢員工。
2. 帶出部門名稱；查無部門時回傳空字串。
</Process>

使用：UserProfileRepository.FindAsync 的第一個查詢。
注意：欄位名稱須與程式中的 GetOrdinal 相同；參數為 @user_id。
*/

SELECT -- 查詢以下欄位
    usr.user_name, -- 員工姓名
    usr.department_id, -- 部門代號
    ISNULL(dept.department_name, N'') AS department_name, -- 部門名稱；沒有對應部門時為空字串
    usr.is_resigned -- 是否已離職
FROM [FSP_CORE].dbo.[apusers] AS usr -- 員工資料表
LEFT JOIN [FSP_CORE].dbo.[departments] AS dept -- 連接部門資料；查無部門時仍保留員工
    ON dept.department_id = usr.department_id -- 以部門代號連接
WHERE usr.user_id = @user_id; -- 只查詢指定的員工
