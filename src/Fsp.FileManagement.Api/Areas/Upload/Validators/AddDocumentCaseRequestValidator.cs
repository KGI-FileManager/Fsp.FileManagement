// ============================================================================
// 檔案：AddDocumentCaseRequestValidator.cs
// 用途：檢核新增案件關聯的欄位：必填與長度
// 說明：規則寫在建構子，使用 FluentValidation 套件，一條規則對應一個欄位
// 使用：UploadService.AddCaseAsync
// 注意：這裡只檢查格式；要查資料庫才知道的規則寫在 Service
// ============================================================================

using FluentValidation; // 輸入檢核套件
using Fsp.FileManagement.Api.Areas.Upload.Models; // 上傳（人員一）的資料格式

namespace Fsp.FileManagement.Api.Areas.Upload.Validators; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// <see cref="AddDocumentCaseRequest"/> 檢核器；長度上限對應 document_case 欄位。
/// </summary>
public sealed class AddDocumentCaseRequestValidator : AbstractValidator<AddDocumentCaseRequest>
{
    /// <summary>初始化 <see cref="AddDocumentCaseRequestValidator"/> 的新執行個體。</summary>
    public AddDocumentCaseRequestValidator()
    {
        RuleFor(request => request.DocumentId).NotEmpty().WithMessage("請指定文件"); // 文件識別碼必填
        RuleFor(request => request.BusinessType) // 檢核業務種類
            .NotEmpty().WithMessage("請輸入業務種類") // 必填
            .MaximumLength(50).WithMessage("業務種類不可超過 50 字"); // 長度上限，須與資料表欄位一致
        RuleFor(request => request.BusinessNumber) // 檢核業務流水號
            .NotEmpty().WithMessage("請輸入業務流水號") // 必填
            .MaximumLength(100).WithMessage("業務流水號不可超過 100 字"); // 長度上限，須與資料表欄位一致
    }
}
