// ============================================================================
// 檔案：IUploadService.cs
// 用途：上傳 Service 的介面，列出可以使用的方法
// 說明：Controller 只認得這個介面，測試時可以換成替身
// 使用：UploadController 使用，UploadService 實作
// 注意：新增方法時，介面與實作要一起修改
// ============================================================================

using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Areas.Upload.Abstractions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 文件上傳服務。
/// </summary>
public interface IUploadService
{
    /// <summary>取得上傳規則。</summary>
    /// <returns>上傳規則。</returns>
    UploadRulesResponse GetRules();

    /// <summary>多檔上傳，整批成立或整批失敗。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>代表非同步作業的工作。</returns>
    /// <exception cref="AppException">檔案不符合規則（400）時擲回。</exception>
    Task UploadAsync(UploadDocumentsRequest request, CancellationToken cancellationToken = default);

    /// <summary>為既有文件新增案件關聯。</summary>
    /// <param name="request">請求內容。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>代表非同步作業的工作。</returns>
    /// <exception cref="AppException">輸入有誤（400）、無權限（403）或文件不存在（404）時擲回。</exception>
    Task AddCaseAsync(AddDocumentCaseRequest request, CancellationToken cancellationToken = default);
}
