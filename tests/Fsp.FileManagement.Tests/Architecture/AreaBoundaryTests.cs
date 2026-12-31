// ============================================================================
// 檔案：AreaBoundaryTests.cs
// 用途：自動檢查專案架構有沒有被破壞
// 說明：讀取程式檔與編譯後的類別，檢查 Area 是否互相使用、API 網址與功能編號是否正確
// 使用：執行 dotnet test 或 GitHub 自動檢查時執行
// 注意：新增或修改 API 網址時，要同步更新 expected 清單
// ============================================================================

using System.Reflection; // 讀取程式本身的類別與方法
using System.Runtime.CompilerServices; // 取得原始檔位置
using System.Text.RegularExpressions; // 正規表示式：檢查文字格式
using Fsp.FileManagement.Api.Areas.Permission.Controllers; // 權限（人員四）的API 入口
using Fsp.FileManagement.Api.Areas.Upload.Controllers; // 上傳（人員一）的API 入口
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能
using Microsoft.AspNetCore.Mvc.Routing; // API 網址的標示

namespace Fsp.FileManagement.Tests.Architecture; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 守住 Area 邊界與 API 規格。
/// </summary>
public class AreaBoundaryTests
{
    private static readonly Assembly _api = typeof(UploadController).Assembly; // 後端專案編譯後的程式，用來檢查所有類別

    // 一個測試案例；DisplayName 是測試清單顯示的名稱
    [Fact(DisplayName = "Area 之間不得直接使用彼此的程式，應透過 Common 的介面")]
    public void Areas_ShouldNotUseEachOther() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        string areasPath = Path.Combine(GetRepositoryRoot(), "src", "Fsp.FileManagement.Api", "Areas"); // Areas 資料夾的位置
        var violations = new List<string>(); // 存放違反規則的項目

        // Act
        foreach (string areaPath in Directory.GetDirectories(areasPath)) // 逐一檢查每個 Area 資料夾
        {
            string areaName = Path.GetFileName(areaPath); // 取得 Area 名稱，例如 Upload
            // 逐一檢查這個 Area 的程式檔
            foreach (string file in Directory.GetFiles(areaPath, "*.cs", SearchOption.AllDirectories))
            {
                violations.AddRange(Regex.Matches(File.ReadAllText(file), @"\bAreas\.(\w+)") // 找出程式中提到的所有 Area 名稱
                    .Where(match => match.Groups[1].Value != areaName) // 只留下不是自己的 Area
                    // 記錄「哪個檔案用了誰」，方便修正
                    .Select(match => $"{areaName}/{Path.GetFileName(file)} -> {match.Groups[1].Value}"));
            }
        }

        // Assert
        Assert.Empty(violations); // 不可以有任何違規項目
    }

    [Fact(DisplayName = "Common 不得依賴任何 Area，Permission 才能整塊抽離")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void Common_ShouldNotUseAreas() // 測試方法，命名為「方法_情境_預期結果」
    {
        string commonPath = Path.Combine(GetRepositoryRoot(), "src", "Fsp.FileManagement.Api", "Common"); // Common 資料夾的位置

        Assert.DoesNotContain( // 不可以有任何一個符合條件的項目
            Directory.GetFiles(commonPath, "*.cs", SearchOption.AllDirectories), // Common 底下的所有程式檔
            // 檔案內容提到 Area 的命名空間
            file => File.ReadAllText(file).Contains("Fsp.FileManagement.Api.Areas", StringComparison.Ordinal));
    }

    // 一個測試案例；DisplayName 是測試清單顯示的名稱
    [Fact(DisplayName = "除了 /api/me，每支 API 都須指定不重複的功能編號，且已列入功能清單 SQL")]
    public void Actions_ShouldRequireRegisteredFunction() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange
        string seedPath = Path.Combine(AppContext.BaseDirectory, "sql", "dml"); // 功能清單 SQL 的位置；建置時會複製到這裡
        string seed = File.ReadAllText(Path.Combine(seedPath, "functions_Seed.sql")) // 讀取正式的功能清單
            + File.ReadAllText(Path.Combine(seedPath, "functions_TestSeed.sql")); // 再加上測試用的功能清單
        List<MethodInfo> actions = _api.GetTypes() // 找出所有 API 方法
            .Where(type => type.IsSubclassOf(typeof(ControllerBase))) // 只看 Controller
            .SelectMany(type => type.GetMethods()) // 取出每個 Controller 的方法
            .Where(method => method.GetCustomAttribute<HttpMethodAttribute>() is not null // 只留下有標示 HttpGet、HttpPost 的方法
                // 排除 /api/me，因為登入後就能使用
                && !(method.DeclaringType == typeof(MeController) && method.Name == nameof(MeController.GetAsync)))
            .ToList(); // 轉成清單

        // Act
        List<long?> functionIds = actions // 收集所有功能編號
            .Select(method => method.GetCustomAttribute<RequireFunctionAttribute>()?.FunctionId) // 取出每支 API 標示的功能編號
            .ToList(); // 轉成清單

        // Assert
        Assert.All(functionIds, id => Assert.NotNull(id)); // 每支 API 都要標示功能編號
        Assert.Equal(functionIds.Count, functionIds.Distinct().Count()); // 功能編號不可重複
        // 每個編號都要寫在功能清單 SQL
        Assert.All(functionIds, id => Assert.Contains($"({id}, ", seed, StringComparison.Ordinal));
    }

    [Fact(DisplayName = "不得使用 EF 或 Dapper")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void Api_ShouldNotReferenceForbiddenPackages() // 測試方法，命名為「方法_情境_預期結果」
    {
        Assert.DoesNotContain(_api.GetReferencedAssemblies(), reference => // 檢查後端引用的所有套件
            reference.Name!.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal) // 不可使用 Entity Framework
            || reference.Name == "Dapper"); // 不可使用 Dapper
    }

    [Fact(DisplayName = "API 路徑應與規格書一致")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void Controllers_ShouldMatchApiSpecification() // 測試方法，命名為「方法_情境_預期結果」
    {
        // Arrange：規格書異動時，與程式在同一個 PR 更新此清單。
        string[] expected =
        [
            "POST api/upload/documents/post", // 人員一
            "GET api/upload/documents/upload-rules/query", // 人員一
            "GET api/upload/upload-batches/query", // 人員一
            "GET api/upload/documents/query", // 人員一
            "POST api/upload/documents/update", // 人員一
            "POST api/edit/documents/versions/upload", // 人員二
            "GET api/edit/documents/versions/query", // 人員二
            "GET api/edit/documents/versions/download/history", // 人員二
            "POST api/edit/documents/versions/delete", // 人員二
            "GET api/share/documents", // 人員三
            "GET api/share/documents/preview", // 人員三
            "GET api/share/documents/download", // 人員三
            "POST api/share/documents/shares/settings", // 人員三
            "GET api/share/documents/shares/history", // 人員三
            "POST api/share/delete", // 人員三
            "GET api/me", // 人員四
            "GET api/me/grants/query", // 人員四，測試用
            "POST api/me/grants/insert", // 人員四，測試用
            "POST api/me/grants/update" // 人員四，測試用
        ];

        // Act
        IEnumerable<string> actual = // 由程式找出實際的 API 清單
            from controller in _api.GetTypes() // 從所有類別中
            where controller.IsSubclassOf(typeof(ControllerBase)) // 挑出 Controller
            from method in controller.GetMethods() // 取出每個方法
            from http in method.GetCustomAttributes<HttpMethodAttribute>() // 取出方法上的 HttpGet、HttpPost
            let prefix = controller.GetCustomAttribute<RouteAttribute>()!.Template // 取得 Controller 的共同網址
            select $"{http.HttpMethods.Single()} {prefix}/{http.Template}".TrimEnd('/'); // 組成「方法 網址」的文字

        // Assert
        Assert.Equal(expected.Order(StringComparer.Ordinal), actual.Order(StringComparer.Ordinal)); // 排序後兩份清單要完全相同
    }

    [Fact(DisplayName = "所有 Controller 都須標示所屬 Area")] // 一個測試案例；DisplayName 是測試清單顯示的名稱
    public void Controllers_ShouldDeclareArea() // 測試方法，命名為「方法_情境_預期結果」
    {
        Assert.All( // 每一個都要符合
            _api.GetTypes().Where(type => type.IsSubclassOf(typeof(ControllerBase))), // 所有 Controller
            type => Assert.Contains( // 檢查標示的 Area 與實際位置
                // 標示的 Area 名稱要出現在命名空間中
                $".Areas.{type.GetCustomAttribute<AreaAttribute>()?.RouteValue}.", type.Namespace + "."));
    }

    private static string GetRepositoryRoot([CallerFilePath] string filePath = "") // 由這個檔案的位置往上找出專案根目錄
    {
        // 本檔位於 tests/Fsp.FileManagement.Tests/Architecture/。
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(filePath)!, "..", "..", ".."));
    }
}
