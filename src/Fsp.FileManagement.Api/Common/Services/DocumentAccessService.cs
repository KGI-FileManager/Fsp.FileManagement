// ============================================================================
// 檔案：DocumentAccessService.cs
// 用途：文件權限的核心規則，決定誰可以查看、預覽、下載、分享、改版或刪除
// 說明：先讀取文件資料，再依「擁有者或同部門 → 群組分享 → 拒絕」的順序判斷
// 使用：所有會存取文件的 Service
// 注意：規則修改後，清單查詢的 SQL 條件與單元測試也要同步修改，否則清單和單筆結果會不一致
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Fsp.FileManagement.Api.Common.Security; // 後端共用的登入與權限
using Microsoft.Extensions.Logging; // 日誌功能

namespace Fsp.FileManagement.Api.Common.Services; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 共用文件權限驗證：判斷「這份文件」能不能存取，與群組功能權限是兩件事。
/// </summary>
/// <remarks>
/// 1. 擁有者與文件所屬部門的人員可存取；刪除版本另須具備「刪除指定版本」功能。
/// 2. 其他人須其所屬群組有有效分享，且只能查看、再分享，以及執行被授予的預覽或下載。
/// 3. 再分享的權限與期限不可超過自己取得的範圍。
/// 4. 其餘一律拒絕。跨部門存取只透過分享，不另設功能編號。
/// </remarks>
public sealed class DocumentAccessService : IDocumentAccessService
{
    private readonly IDocumentAccessRepository _repository; // 讀取文件權限資料的介面
    private readonly ICurrentUser _currentUser; // 目前登入的人
    private readonly ILogger<DocumentAccessService> _logger; // 寫入日誌的工具

    /// <summary>初始化 <see cref="DocumentAccessService"/> 的新執行個體。</summary>
    /// <param name="repository">文件權限資料存取介面。</param>
    /// <param name="currentUser">目前登入者。</param>
    /// <param name="logger">日誌記錄服務。</param>
    public DocumentAccessService(
        // 依序為資料存取、目前登入者與日誌工具
        IDocumentAccessRepository repository, ICurrentUser currentUser, ILogger<DocumentAccessService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository)); // 保存注入的物件；沒有提供時立即報錯
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser)); // 保存注入的物件；沒有提供時立即報錯
        _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // 保存注入的物件；沒有提供時立即報錯
    }

    /// <inheritdoc />
    public async Task EnsureAllowedAsync(
        string documentId, DocumentAction action, CancellationToken cancellationToken = default) // 文件識別碼、操作種類與取消標記
    {
        // 讀取這份文件的擁有者、部門與分享；不存在時擲回 404
        DocumentAccessFacts facts = await GetFactsAsync(documentId, cancellationToken);
        if (!IsAllowed(facts, action)) // 依規則判斷後，不允許這個操作
        {
            // 記錄被拒絕的操作，方便稽核
            _logger.LogWarning("文件存取遭拒，文件：{DocumentId}，操作：{Action}", documentId, action);
            throw AppException.Forbidden(); // 回傳 403
        }
    }

    /// <inheritdoc />
    public async Task EnsureCanShareAsync(
        // 文件識別碼、要授予的內容與取消標記
        string documentId, EffectiveShare requested, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(requested); // 沒有提供分享內容時立即報錯
        // 讀取這份文件的擁有者、部門與分享；不存在時擲回 404
        DocumentAccessFacts facts = await GetFactsAsync(documentId, cancellationToken);
        if (IsOwnerOrSameDepartment(facts)) // 是擁有者或同部門
        {
            return; // 不需要再處理，直接結束
        }

        // 只考慮期限足以涵蓋本次分享的授權，避免以短期權限換取長期權限。
        List<EffectiveShare> covering = facts.Shares
            // 自己的分享不限期，或到期日不早於要授予的期限
            .Where(share => share.ExpiresAt is null || requested.ExpiresAt <= share.ExpiresAt)
            .ToList(); // 轉成清單
        bool isCovered = covering.Count > 0 // 自己至少有一筆期限足夠的分享
            && (!requested.CanPreview || covering.Any(share => share.CanPreview)) // 要授予預覽時，自己也要能預覽
            && (!requested.CanDownload || covering.Any(share => share.CanDownload)); // 要授予下載時，自己也要能下載

        if (!isCovered) // 要授予的內容超過自己的範圍
        {
            _logger.LogWarning("再分享遭拒，文件：{DocumentId}", documentId); // 記錄被拒絕的分享
            throw AppException.Forbidden("分享的權限或期限不可超過您取得的範圍"); // 回傳 403 並說明原因
        }
    }

    /// <inheritdoc />
    public DocumentAccessScope GetScope()
    {
        // 提供清單查詢使用的條件
        return new DocumentAccessScope(_currentUser.UserId, _currentUser.DepartmentId, _currentUser.GroupNumbers);
    }

    // 取得權限資料；兩個公開方法共用
    private async Task<DocumentAccessFacts> GetFactsAsync(string documentId, CancellationToken cancellationToken)
    {
        return await _repository.FindAsync(documentId, _currentUser.GroupNumbers, cancellationToken) // 依文件與自己的群組查詢
            ?? throw AppException.NotFound("文件不存在或已刪除"); // 查無資料時擲回 404
    }

    private bool IsAllowed(DocumentAccessFacts facts, DocumentAction action) // 文件權限的核心規則，由上往下依序判斷
    {
        // 刪除另外需要刪除功能，即使是同部門
        if (action == DocumentAction.DeleteVersion && !_currentUser.HasFunction(FunctionIds.DeleteVersion))
        {
            return false; // 不允許
        }

        if (IsOwnerOrSameDepartment(facts)) // 是擁有者或同部門
        {
            return true; // 允許
        }

        return action switch // 其他部門的人，依收到的分享判斷
        {
            DocumentAction.View or DocumentAction.Share => facts.Shares.Count > 0, // 有任何一筆有效分享，就能查看與再分享
            DocumentAction.Preview => facts.Shares.Any(share => share.CanPreview), // 分享內容要允許預覽
            DocumentAction.Download => facts.Shares.Any(share => share.CanDownload), // 分享內容要允許下載
            _ => false // 其他操作一律不允許，例如改版
        };
    }

    // 員工調部門後的規則若有調整，只需修改此處與清單查詢的 SQL。
    private bool IsOwnerOrSameDepartment(DocumentAccessFacts facts)
    {
        // 擁有者是自己，或文件屬於自己的部門
        return facts.OwnerId == _currentUser.UserId || facts.DepartmentId == _currentUser.DepartmentId;
    }
}
