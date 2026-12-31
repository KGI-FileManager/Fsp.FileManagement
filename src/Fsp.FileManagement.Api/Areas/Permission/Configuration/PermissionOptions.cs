// ============================================================================
// 檔案：PermissionOptions.cs
// 用途：對應設定檔 Permission 節點的類別，包含測試群組與測試帳號
// 說明：程式啟動時，.NET 會依名稱把設定檔內容填入這些屬性
// 使用：PermissionServiceExtensions 與 DevUserProfileRepository
// 注意：屬性名稱須與設定檔相同；測試帳號只在開發環境使用
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Permission.Configuration; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 權限來源組態。
/// </summary>
public sealed class PermissionOptions
{
    /// <summary>組態節點名稱。</summary>
    public const string SectionName = "Permission";

    /// <summary>取得或設定是否讀取 FSP_CORE；false 時使用測試群組與測試帳號，不需資料庫。</summary>
    public bool UseDatabase { get; set; } = true;

    /// <summary>取得或設定測試群組，等同 groups 加上 group_functions。</summary>
    public List<DevGroup> DevGroups { get; set; } = [];

    /// <summary>取得或設定測試帳號，等同 apusers 加上 group_user。</summary>
    public List<DevUser> DevUsers { get; set; } = [];
}

/// <summary>
/// 測試群組。
/// </summary>
public sealed class DevGroup
{
    /// <summary>取得或設定群組編號。</summary>
    public string GroupNumber { get; set; } = string.Empty;

    /// <summary>取得或設定群組名稱。</summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>取得或設定群組所屬部門。</summary>
    public string DepartmentId { get; set; } = string.Empty;

    /// <summary>取得或設定可用功能編號。</summary>
    public long[] FunctionIds { get; set; } = [];
}

/// <summary>
/// 測試帳號。
/// </summary>
public sealed class DevUser
{
    /// <summary>取得或設定員工代號。</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>取得或設定員工姓名。</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>取得或設定部門代號。</summary>
    public string DepartmentId { get; set; } = string.Empty;

    /// <summary>取得或設定部門名稱。</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>取得或設定所屬群組編號。</summary>
    public string[] GroupNumbers { get; set; } = [];
}
