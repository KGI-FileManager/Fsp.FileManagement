// ============================================================================
// 檔案：UploadRulesResponse.cs
// 用途：回傳給前端的上傳規則格式
// 說明：前端依這份規則先檢查檔案，並顯示在上傳視窗
// 使用：UploadService 建立，前端 types.ts 的 UploadRules 接收
// 注意：欄位增減時，前端型別要一起修改
// ============================================================================

namespace Fsp.FileManagement.Api.Areas.Upload.Models; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 上傳規則回應。
/// </summary>
/// <param name="AllowedExtensions">副檔名白名單。</param>
/// <param name="MaxFileSizeBytes">單檔大小上限（位元組）。</param>
/// <param name="MaxTotalSizeBytes">單批總容量上限（位元組）。</param>
/// <param name="MaxFileCount">單批筆數上限。</param>
public sealed record UploadRulesResponse(
    // 各欄位的意義見上方的 param 說明
    string[] AllowedExtensions, long MaxFileSizeBytes, long MaxTotalSizeBytes, int MaxFileCount);
