// ============================================================================
// 檔案：MeController.cs
// 用途：取得目前登入者的身分、部門、群組與可用功能
// 說明：這是已完成的範例，流程為 Controller → Service → Repository → SQL
// 使用：前端開啟網站時最先呼叫，用來決定顯示哪些頁面與按鈕
// 注意：登入後就能使用，因此不需要功能編號
// ============================================================================

using Fsp.FileManagement.Api.Areas.Permission.Models; // 權限（人員四）的資料格式
using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式
using Microsoft.AspNetCore.Authorization; // 授權（權限檢查）功能
using Microsoft.AspNetCore.Mvc; // Controller 與 API 功能

namespace Fsp.FileManagement.Api.Areas.Permission.Controllers; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 目前身分 API。
/// </summary>
[Area("Permission")]
[ApiController] // 啟用 API 專用行為，例如自動檢查輸入格式
[Route("api/me")] // 這個 Controller 的共同網址：/api/me
[Authorize] // 必須登入才能使用這個 Controller
public sealed class MeController : ControllerBase // ControllerBase 提供 API 常用的功能
{
    private readonly ICurrentUser _currentUser; // 目前登入的人
    private readonly IUserPermissionProvider _permissionProvider; // 使用者權限的來源

    /// <summary>初始化 <see cref="MeController"/> 的新執行個體。</summary>
    /// <param name="currentUser">目前登入者。</param>
    /// <param name="permissionProvider">使用者權限來源。</param>
    public MeController(ICurrentUser currentUser, IUserPermissionProvider permissionProvider)
    {
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser)); // 保存注入的物件；沒有提供時立即報錯
        // 保存注入的物件；沒有提供時立即報錯
        _permissionProvider = permissionProvider ?? throw new ArgumentNullException(nameof(permissionProvider));
    }

    /// <summary>sd-api-401 取得目前身分、部門、群組及可用功能（已完成，作為各 Area 的實作範例）。</summary>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>目前身分。</returns>
    [HttpGet]
    public async Task<ApiResponse<MeResponse>> GetAsync(CancellationToken cancellationToken) // API 方法；回傳統一格式
    {
        // 依目前登入的員工代號，取得最新的身分與權限
        UserPermission user = await _permissionProvider.GetAsync(_currentUser.UserId, cancellationToken);
        return ApiResponse.Ok(new MeResponse( // 包成統一回應格式回傳
            user.UserId, user.UserName, user.DepartmentId, user.DepartmentName, // 員工與部門資料
            user.Groups, user.FunctionIds)); // 所屬群組與可用功能；前端用功能編號決定顯示哪些按鈕
    }
}
