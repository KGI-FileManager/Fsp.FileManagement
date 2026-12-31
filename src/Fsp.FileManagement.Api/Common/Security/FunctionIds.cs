// ============================================================================
// 檔案：FunctionIds.cs
// 用途：集中定義每支 API 的功能編號
// 說明：編號對應 FSP_CORE 的 functions 資料表；程式只判斷編號，不判斷角色名稱
// 使用：各 Controller 的 RequireFunction 與文件權限檢查
// 注意：目前是暫定編號。修改時，前端 functionIds.ts、functions_Seed.sql 與 DevGroups 要一起修改
// ============================================================================

namespace Fsp.FileManagement.Api.Common.Security; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 功能編號，對應 FSP_CORE.dbo.functions.id。編號為暫定值，正式編號確定後只需修改此檔、
/// 前端 functionIds.ts 與 sql/dml/functions_Seed.sql。
/// </summary>
public static class FunctionIds
{
    /// <summary>多檔上傳（sd-api-101）。</summary>
    public const long UploadDocuments = 3101;

    /// <summary>取得上傳規則（sd-api-102）。</summary>
    public const long GetUploadRules = 3102;

    /// <summary>查詢批次上傳結果（sd-api-103）。</summary>
    public const long GetUploadBatch = 3103;

    /// <summary>查詢案件關聯（sd-api-104）。</summary>
    public const long GetDocumentCases = 3104;

    /// <summary>新增案件關聯（sd-api-105）。</summary>
    public const long AddDocumentCase = 3105;

    /// <summary>上傳新版本（sd-api-201）。</summary>
    public const long UploadVersion = 3201;

    /// <summary>查詢版本清單（sd-api-202）。</summary>
    public const long GetVersions = 3202;

    /// <summary>下載歷史版本（sd-api-203）。</summary>
    public const long DownloadHistoryVersion = 3203;

    /// <summary>刪除指定版本（sd-api-204）。</summary>
    public const long DeleteVersion = 3204;

    /// <summary>查詢文件清單（sd-api-301）。</summary>
    public const long SearchDocuments = 3301;

    /// <summary>預覽文件（sd-api-302）。</summary>
    public const long PreviewDocument = 3302;

    /// <summary>下載文件（sd-api-303）。</summary>
    public const long DownloadDocument = 3303;

    /// <summary>建立分享（sd-api-304）。</summary>
    public const long CreateShare = 3304;

    /// <summary>查詢分享紀錄（sd-api-305）。</summary>
    public const long GetShareHistory = 3305;

    /// <summary>撤銷分享（sd-api-306）。</summary>
    public const long RevokeShare = 3306;

    /// <summary>測試用：查詢群組功能授權（sd-api-402）。</summary>
    public const long GetGrants = 3402;

    /// <summary>測試用：新增群組功能授權（sd-api-403）。</summary>
    public const long CreateGrant = 3403;

    /// <summary>測試用：更新群組功能授權（sd-api-404）。</summary>
    public const long UpdateGrant = 3404;
}
