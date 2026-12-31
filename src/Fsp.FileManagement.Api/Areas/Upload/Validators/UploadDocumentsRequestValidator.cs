// ============================================================================
// 檔案：UploadDocumentsRequestValidator.cs
// 用途：檢核整批上傳的檔案數與總容量
// 說明：上限來自設定檔的 FileRules，不寫死在程式
// 使用：UploadService.UploadAsync
// 注意：單檔的大小、類型與內容由 Common 的 FileValidator 檢查，不要重複寫
// ============================================================================

using FluentValidation; // 輸入檢核套件
using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Areas.Upload.Validators; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// <see cref="UploadDocumentsRequest"/> 檢核器；只檢查整批的筆數與總容量，單檔由 IFileValidator 檢查。
/// </summary>
public sealed class UploadDocumentsRequestValidator : AbstractValidator<UploadDocumentsRequest>
{
    /// <summary>初始化 <see cref="UploadDocumentsRequestValidator"/> 的新執行個體。</summary>
    /// <param name="options">檔案規則組態。</param>
    public UploadDocumentsRequestValidator(IOptions<FileRuleOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        FileRuleOptions rules = options.Value; // 取出設定檔的上傳規則

        // Stop：前一項不通過就不再往下檢查，避免同時出現多個訊息。
        RuleFor(request => request.Files)
            .Cascade(CascadeMode.Stop) // 前一項不通過時，不再檢查下一項
            .NotEmpty().WithMessage("請至少選取一個檔案") // 至少要有一個檔案
            .Must(files => files.Count <= rules.MaxFileCount) // 檔案數不可超過上限，剛好等於時可以通過
            .WithMessage($"一次最多上傳 {rules.MaxFileCount} 個檔案") // 超過檔案數時的訊息
            .Must(files => files.Sum(file => file.Length) <= rules.MaxTotalSizeBytes) // 所有檔案大小相加後，不可超過總容量
            .WithMessage($"檔案總容量不可超過 {rules.MaxTotalSizeBytes / 1024 / 1024} MB"); // 超過總容量時的訊息；位元組換算成 MB
    }
}
