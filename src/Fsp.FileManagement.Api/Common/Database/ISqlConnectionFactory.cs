// ============================================================================
// 檔案：ISqlConnectionFactory.cs
// 用途：建立資料庫連線的介面
// 說明：集中管理連線，Repository 不必知道連線字串
// 使用：所有 Repository
// 注意：呼叫端要用 await using，確保連線會關閉
// ============================================================================

using Microsoft.Data.SqlClient; // SQL Server 連線（ADO.NET）

namespace Fsp.FileManagement.Api.Common.Database; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 建立資料庫連線。跨資料庫查詢以三段式名稱處理，因此共用同一連線。
/// </summary>
public interface ISqlConnectionFactory
{
    /// <summary>建立並開啟連線，由呼叫端以 await using 釋放。</summary>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>已開啟的連線。</returns>
    /// <exception cref="SqlException">連線失敗時擲回。</exception>
    Task<SqlConnection> OpenAsync(CancellationToken cancellationToken = default);
}
