// ============================================================================
// 檔案：UserProfileRepository.cs
// 用途：從 FSP_CORE 讀取員工、群組與可用功能
// 說明：依序執行三個 .sql 檔，並共用同一條連線；這是 ADO.NET 寫法的完整範例
// 使用：設定 Permission:UseDatabase 為 true 時使用
// 注意：只負責讀取資料，不判斷帳號能不能使用
// ============================================================================

using System.Data; // 資料庫欄位型別
using System.Globalization; // 語系與格式
using Fsp.FileManagement.Api.Areas.Permission.Abstractions; // 權限（人員四）的介面
using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式
using Fsp.FileManagement.Api.Common.Database; // 後端共用的資料庫工具
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.Data.SqlClient; // SQL Server 連線（ADO.NET）

namespace Fsp.FileManagement.Api.Areas.Permission.Repository; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 由 FSP_CORE 讀取使用者身分。
/// </summary>
public sealed class UserProfileRepository : IUserProfileRepository
{
    private const string SqlFolder = "Areas/Permission/sql/sd-api-401_me"; // 這支 API 使用的 SQL 資料夾

    private readonly ISqlConnectionFactory _connectionFactory; // 開啟資料庫連線的工具
    private readonly ISqlFileReader _sqlFileReader; // 讀取 .sql 檔案的工具

    /// <summary>初始化 <see cref="UserProfileRepository"/> 的新執行個體。</summary>
    /// <param name="connectionFactory">資料庫連線工廠。</param>
    /// <param name="sqlFileReader">SQL 檔案讀取器。</param>
    public UserProfileRepository(ISqlConnectionFactory connectionFactory, ISqlFileReader sqlFileReader)
    {
        // 保存注入的物件；沒有提供時立即報錯
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        // 保存注入的物件；沒有提供時立即報錯
        _sqlFileReader = sqlFileReader ?? throw new ArgumentNullException(nameof(sqlFileReader));
    }

    /// <inheritdoc />
    /// <exception cref="SqlException">當資料庫操作失敗時擲回。</exception>
    public async Task<UserProfile?> FindAsync(string userId, CancellationToken cancellationToken = default)
    {
        // 開啟連線；await using 會在結束時自動關閉
        await using SqlConnection connection = await _connectionFactory.OpenAsync(cancellationToken);

        string userName; // 員工姓名，稍後由資料庫填入
        string departmentId; // 部門代號，稍後由資料庫填入
        string departmentName; // 部門名稱，稍後由資料庫填入
        bool isResigned; // 是否離職，稍後由資料庫填入

        await using (SqlCommand command = await CreateCommandAsync( // 建立查詢指令，使用後自動釋放
            connection, "sd-api-401_GetUser.sql", userId, cancellationToken)) // 查詢員工基本資料
        await using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken)) // 執行查詢，逐列讀取結果
        {
            if (!await reader.ReadAsync(cancellationToken)) // 讀取第一列；沒有資料時為 false
            {
                return null; // 查無資料
            }

            userName = reader.GetString(reader.GetOrdinal("user_name")); // 讀取 user_name 欄位
            departmentId = reader.GetString(reader.GetOrdinal("department_id")); // 讀取 department_id 欄位
            departmentName = reader.GetString(reader.GetOrdinal("department_name")); // 讀取 department_name 欄位
            isResigned = reader.GetBoolean(reader.GetOrdinal("is_resigned")); // 讀取 is_resigned 欄位
        }

        var groups = new List<UserGroup>(); // 存放查到的群組
        await using (SqlCommand command = await CreateCommandAsync( // 建立查詢指令，使用後自動釋放
            connection, "sd-api-401_GetUserGroups.sql", userId, cancellationToken)) // 查詢所屬群組
        await using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken)) // 執行查詢，逐列讀取結果
        {
            while (await reader.ReadAsync(cancellationToken)) // 每次讀取一列，直到沒有資料
            {
                groups.Add(new UserGroup( // 把這一列轉成群組物件
                    // 群組編號轉成字串；固定格式，不受電腦語系影響
                    reader.GetDecimal(reader.GetOrdinal("group_number")).ToString("0", CultureInfo.InvariantCulture),
                    reader.GetString(reader.GetOrdinal("group_name")), // 群組名稱
                    reader.GetString(reader.GetOrdinal("group_department_id")))); // 群組所屬部門
            }
        }

        var functionIds = new List<long>(); // 存放查到的功能編號
        await using (SqlCommand command = await CreateCommandAsync( // 建立查詢指令，使用後自動釋放
            connection, "sd-api-401_GetUserFunctions.sql", userId, cancellationToken)) // 查詢可用功能
        await using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken)) // 執行查詢，逐列讀取結果
        {
            while (await reader.ReadAsync(cancellationToken)) // 每次讀取一列，直到沒有資料
            {
                functionIds.Add((long)reader.GetDecimal(reader.GetOrdinal("function_id"))); // 把資料庫的 numeric 轉成 long 後加入
            }
        }

        // 組成完整的使用者資料
        return new UserProfile(userId, userName, departmentId, departmentName, isResigned, groups, functionIds);
    }

    private async Task<SqlCommand> CreateCommandAsync( // 三個查詢共用的方法：讀取 SQL 並設定參數
        // 連線、SQL 檔名、員工代號與取消標記
        SqlConnection connection, string fileName, string userId, CancellationToken cancellationToken)
    {
        string sql = await _sqlFileReader.ReadAsync($"{SqlFolder}/{fileName}", cancellationToken); // 讀取 .sql 檔案的內容
        var command = new SqlCommand(sql, connection); // 以 SQL 與連線建立查詢指令
        command.Parameters.Add("@user_id", SqlDbType.NVarChar, 30).Value = userId; // 以參數傳入員工代號，避免 SQL Injection
        return command; // 交給呼叫端執行
    }
}
