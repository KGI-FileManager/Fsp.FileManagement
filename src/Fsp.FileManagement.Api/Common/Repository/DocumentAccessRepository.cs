// ============================================================================
// 檔案：DocumentAccessRepository.cs
// 用途：從資料庫讀取文件的擁有者、部門與有效分享
// 說明：一次查詢取得所有資料；一筆分享一列，因此使用迴圈收集
// 使用：DocumentAccessService 透過介面使用
// 注意：只讀取資料，不判斷能不能存取
// ============================================================================

using System.Data; // 資料庫欄位型別
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Database; // 後端共用的資料庫工具
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.Data.SqlClient; // SQL Server 連線（ADO.NET）

namespace Fsp.FileManagement.Api.Common.Repository; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 由 FSP_FILE_MANAGEMENT 讀取文件權限資料。
/// </summary>
public sealed class DocumentAccessRepository : IDocumentAccessRepository
{
    private readonly ISqlConnectionFactory _connectionFactory; // 開啟資料庫連線的工具
    private readonly ISqlFileReader _sqlFileReader; // 讀取 .sql 檔案的工具

    /// <summary>初始化 <see cref="DocumentAccessRepository"/> 的新執行個體。</summary>
    /// <param name="connectionFactory">資料庫連線工廠。</param>
    /// <param name="sqlFileReader">SQL 檔案讀取器。</param>
    public DocumentAccessRepository(ISqlConnectionFactory connectionFactory, ISqlFileReader sqlFileReader)
    {
        // 保存注入的物件；沒有提供時立即報錯
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        // 保存注入的物件；沒有提供時立即報錯
        _sqlFileReader = sqlFileReader ?? throw new ArgumentNullException(nameof(sqlFileReader));
    }

    /// <inheritdoc />
    /// <exception cref="SqlException">當資料庫操作失敗時擲回。</exception>
    public async Task<DocumentAccessFacts?> FindAsync(
        // 文件識別碼、群組編號與取消標記
        string documentId, IReadOnlyCollection<string> groupNumbers, CancellationToken cancellationToken = default)
    {
        string sql = await _sqlFileReader.ReadAsync( // 讀取 .sql 檔案的內容
            "Common/sql/document-access/document-access_GetFacts.sql", cancellationToken); // SQL 檔案的位置

        // 開啟連線；await using 會在結束時自動關閉
        await using SqlConnection connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection); // 建立查詢指令，使用後自動釋放
        // 以參數傳入文件識別碼，避免 SQL Injection
        command.Parameters.Add("@document_id", SqlDbType.NVarChar, 50).Value = documentId;
        // 群組編號以逗號連接；-1 代表不限長度
        command.Parameters.Add("@group_numbers", SqlDbType.NVarChar, -1).Value = string.Join(',', groupNumbers);

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken); // 執行查詢，逐列讀取結果
        if (!await reader.ReadAsync(cancellationToken)) // 讀取第一列；沒有資料時為 false
        {
            return null; // 查無資料
        }

        string ownerId = reader.GetString(reader.GetOrdinal("owner_id")); // 讀取文件擁有者
        string departmentId = reader.GetString(reader.GetOrdinal("department_id")); // 讀取文件所屬部門
        int recipientOrdinal = reader.GetOrdinal("recipient_id"); // 先取得欄位位置，迴圈中不必重複尋找
        int expiresAtOrdinal = reader.GetOrdinal("expires_at"); // 先取得欄位位置，迴圈中不必重複尋找

        // 每筆有效分享一列；沒有分享時仍有一列，但分享欄位為 NULL。
        var shares = new List<EffectiveShare>();
        do // 第一列已經讀取，因此先處理再讀下一列
        {
            if (!await reader.IsDBNullAsync(recipientOrdinal, cancellationToken)) // 這一列有分享資料
            {
                DateTime? expiresAt = await reader.IsDBNullAsync(expiresAtOrdinal, cancellationToken) // 判斷到期時間是否為空值
                    ? null // 空值代表不限期
                    : reader.GetDateTime(expiresAtOrdinal); // 有值時讀取到期時間
                shares.Add(new EffectiveShare( // 加入一筆有效分享
                    reader.GetBoolean(reader.GetOrdinal("can_preview")), // 是否可以預覽
                    reader.GetBoolean(reader.GetOrdinal("can_download")), // 是否可以下載
                    expiresAt)); // 到期時間
            }
        }
        while (await reader.ReadAsync(cancellationToken)); // 繼續讀取下一列，直到沒有資料

        return new DocumentAccessFacts(ownerId, departmentId, shares); // 組成判斷權限需要的資料
    }
}
