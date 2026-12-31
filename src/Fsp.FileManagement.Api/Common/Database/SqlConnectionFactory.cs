// ============================================================================
// 檔案：SqlConnectionFactory.cs
// 用途：建立並開啟 SQL Server 連線
// 說明：連線失敗時會先釋放資源，再把錯誤往外傳
// 使用：所有 Repository 透過 ISqlConnectionFactory 使用
// 注意：跨資料庫查詢使用三段式名稱，因此只需要一條連線
// ============================================================================

using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Microsoft.Data.SqlClient; // SQL Server 連線（ADO.NET）
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Common.Database; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// <see cref="ISqlConnectionFactory"/> 的預設實作。
/// </summary>
public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString; // 資料庫連線字串

    /// <summary>初始化 <see cref="SqlConnectionFactory"/> 的新執行個體。</summary>
    /// <param name="options">資料庫組態。</param>
    public SqlConnectionFactory(IOptions<DatabaseOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        _connectionString = options.Value.ConnectionString; // 從設定取得連線字串
    }

    /// <inheritdoc />
    public async Task<SqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_connectionString); // 建立連線物件，此時尚未連線
        try // 嘗試執行，失敗時跳到 catch
        {
            await connection.OpenAsync(cancellationToken); // 實際連線到資料庫
            return connection; // 交給呼叫端使用並負責關閉
        }
        catch // 任何錯誤都會進入這裡
        {
            await connection.DisposeAsync(); // 釋放連線，避免占用資源
            throw; // 把原本的錯誤往外傳
        }
    }
}
