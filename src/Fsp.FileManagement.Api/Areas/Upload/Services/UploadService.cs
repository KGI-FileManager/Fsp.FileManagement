// ============================================================================
// 檔案：UploadService.cs
// 用途：上傳的商業邏輯：提供上傳規則、檢核上傳內容、檢查文件權限
// 說明：固定順序為「檢核輸入 → 檢查文件權限 → 執行功能」，可作為其他 Service 的範例
// 使用：由 UploadController 透過 IUploadService 呼叫
// 注意：不可在這裡寫 SQL，讀寫資料庫要交給 Repository
// ============================================================================

using FluentValidation; // 輸入檢核套件
using Fsp.FileManagement.Api.Areas.Upload.Abstractions; // 上傳（人員一）的介面
using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Fsp.FileManagement.Api.Common.Extensions; // 後端共用的註冊方法
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Areas.Upload.Services; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// <see cref="IUploadService"/> 的預設實作。
/// </summary>
public sealed class UploadService : IUploadService
{
    private readonly FileRuleOptions _rules; // 上傳規則設定
    private readonly IValidator<AddDocumentCaseRequest> _addCaseValidator; // 新增案件關聯的檢核器
    private readonly IValidator<UploadDocumentsRequest> _uploadValidator; // 多檔上傳的檢核器
    private readonly IDocumentAccessService _documentAccessService; // 共用的文件權限檢查
    private readonly ILogger<UploadService> _logger; // 寫入日誌的工具

    /// <summary>初始化 <see cref="UploadService"/> 的新執行個體。</summary>
    /// <param name="options">檔案規則組態。</param>
    /// <param name="addCaseValidator">新增案件關聯檢核器。</param>
    /// <param name="uploadValidator">多檔上傳檢核器。</param>
    /// <param name="documentAccessService">共用文件權限驗證。</param>
    /// <param name="logger">日誌記錄服務。</param>
    public UploadService(
        IOptions<FileRuleOptions> options, // 設定檔的上傳規則
        IValidator<AddDocumentCaseRequest> addCaseValidator, // 新增案件關聯的檢核器
        IValidator<UploadDocumentsRequest> uploadValidator, // 多檔上傳的檢核器
        IDocumentAccessService documentAccessService, // 共用的文件權限檢查
        ILogger<UploadService> logger) // 寫入日誌的工具
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        _rules = options.Value; // 取出設定值並保存
        // 保存注入的物件；沒有提供時立即報錯
        _addCaseValidator = addCaseValidator ?? throw new ArgumentNullException(nameof(addCaseValidator));
        // 保存注入的物件；沒有提供時立即報錯
        _uploadValidator = uploadValidator ?? throw new ArgumentNullException(nameof(uploadValidator));
        _documentAccessService = documentAccessService // 保存注入的物件，供其他方法使用
            ?? throw new ArgumentNullException(nameof(documentAccessService)); // 沒有提供時立即報錯
        _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <inheritdoc />
    public UploadRulesResponse GetRules()
    {
        return new UploadRulesResponse( // 建立回傳給前端的規則
            // 依序為副檔名、單檔上限、總容量上限、檔案數上限
            _rules.AllowedExtensions, _rules.MaxFileSizeBytes, _rules.MaxTotalSizeBytes, _rules.MaxFileCount);
    }

    /// <inheritdoc />
    public async Task UploadAsync(UploadDocumentsRequest request, CancellationToken cancellationToken = default)
    {
        // 先檢查整批，再處理單檔；避免檔案太多時還逐一讀取內容。
        await _uploadValidator.EnsureValidAsync(request, cancellationToken);

        // 由人員一接續：逐檔呼叫 IFileValidator.ValidateAsync → 儲存檔案 → 寫入資料庫，完成後移除下列兩行。
        _logger.LogInformation("多檔上傳尚未實作，檔案數：{FileCount}", request.Files.Count);
        throw AppException.NotImplemented("人員一"); // 尚未實作，回傳 501；完成後以實際程式取代
    }

    /// <inheritdoc />
    public async Task AddCaseAsync(AddDocumentCaseRequest request, CancellationToken cancellationToken = default)
    {
        // 固定順序：1. 檢核輸入 → 2. 檢查文件權限 → 3. 執行功能。
        await _addCaseValidator.EnsureValidAsync(request, cancellationToken);
        await _documentAccessService.EnsureAllowedAsync( // 檢查能不能操作這份文件；沒有權限時擲回 403
            request.DocumentId, DocumentAction.LinkCase, cancellationToken); // 要檢查的文件與操作種類

        // 由人員一接續：建立 Repository 與 .sql 後，在此呼叫並移除下列兩行。
        _logger.LogInformation("新增案件關聯尚未實作，文件：{DocumentId}", request.DocumentId);
        throw AppException.NotImplemented("人員一"); // 尚未實作，回傳 501；完成後以實際程式取代
    }
}
