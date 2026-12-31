// ============================================================================
// 檔案：SqlFileTests.cs
// 用途：自動檢查所有 .sql 檔是否符合規範
// 說明：檢查開頭註解，並尋找 SELECT *、預存程序等禁用語法
// 使用：執行 dotnet test 或 GitHub 自動檢查時執行
// 注意：規範新增禁用語法時，在 forbidden 加入
// ============================================================================

using System.Text.RegularExpressions; // 正規表示式：檢查文字格式

namespace Fsp.FileManagement.Tests.Architecture; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 以自動檢查守住 SQL 撰寫規範。
/// </summary>
public class SqlFileTests
{
    [Fact(DisplayName = "SQL 檔須有開頭註解，且不得使用禁用語法")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void SqlFiles_ShouldFollowRules() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        string[] files = Directory.GetFiles(AppContext.BaseDirectory, "*.sql", SearchOption.AllDirectories); // 找出所有 SQL 檔
        var forbidden = new Regex( // 規範禁止使用的 SQL 語法
            // 禁止 SELECT *、NOLOCK、UTC 時間、TRUNCATE、CURSOR 等
            @"SELECT\s+\*|\bNOLOCK\b|\bGETUTCDATE\b|\bSYSUTCDATETIME\b|\bTRUNCATE\b|\bCURSOR\b|\bWAITFOR\b"
            + @"|\bRAISERROR\b|\bTHROW\b|\bBEGIN\s+TRAN|\bEXEC(UTE)?\b" // 禁止在 SQL 內擲錯、開始交易或執行其他程式
            // 禁止預存程序、觸發程序、函式與排序規則
            + @"|\bPROC(EDURE)?\b|\bTRIGGER\b|\bFUNCTION\b|\bSTRING_SPLIT\b|\bOPENJSON\b|\bCOLLATE\b|\bsp_executesql\b",
            RegexOptions.IgnoreCase); // 不分大小寫

        // Act
        List<string> violations = files.Where(file => // 找出不符合規範的 SQL 檔
        {
            string content = File.ReadAllText(file).TrimStart('\uFEFF'); // 讀取內容，並去掉檔案開頭的特殊標記
            // 去掉註解，只檢查真正的 SQL
            string code = Regex.Replace(content, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
            // 沒有開頭註解，或使用禁用語法，都算違規
            return !content.StartsWith("/*", StringComparison.Ordinal) || forbidden.IsMatch(code);
        }).ToList(); // 轉成清單

        // Assert
        Assert.NotEmpty(files); // 確認有找到 SQL 檔，避免測試沒有檢查到任何東西
        Assert.Empty(violations); // 不可以有任何違規項目
    }
}
