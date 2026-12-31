// ============================================================================
// 檔案：ValidatorExtensions.cs
// 用途：執行輸入檢核，不通過時擲回統一格式的錯誤
// 說明：把多個錯誤依欄位整理，讓前端知道哪個欄位有問題
// 使用：各 Area 的 Service
// 注意：Service 只需要呼叫 EnsureValidAsync，不必自己處理錯誤清單
// ============================================================================

using System.Text.Json; // JSON 名稱規則
using FluentValidation; // 輸入檢核套件
using FluentValidation.Results; // 檢核結果的型別
using Fsp.FileManagement.Api.Common.Models; // 後端共用的資料格式

namespace Fsp.FileManagement.Api.Common.Extensions; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// FluentValidation 擴充方法。
/// </summary>
public static class ValidatorExtensions
{
    /// <summary>執行檢核，失敗時擲回含欄位錯誤（camelCase 欄位名）的 <see cref="AppException"/>。</summary>
    /// <typeparam name="T">受檢核型別。</typeparam>
    /// <param name="validator">檢核器。</param>
    /// <param name="instance">受檢核物件。</param>
    /// <param name="cancellationToken">取消標記。</param>
    /// <returns>代表非同步作業的工作。</returns>
    /// <exception cref="AppException">檢核未通過時擲回。</exception>
    public static async Task EnsureValidAsync<T>(
        // this 代表擴充方法；依序為檢核器、受檢物件與取消標記
        this IValidator<T> validator, T instance, CancellationToken cancellationToken = default)
    {
        ValidationResult result = await validator.ValidateAsync(instance, cancellationToken); // 執行檢核
        if (result.IsValid) // 全部通過
        {
            return; // 不需要再處理，直接結束
        }

        Dictionary<string, string[]> fieldErrors = result.Errors // 把錯誤整理成「欄位 → 訊息清單」
            // 相同欄位的錯誤放在一起；欄位名稱轉成小寫開頭，與前端一致
            .GroupBy(error => JsonNamingPolicy.CamelCase.ConvertName(error.PropertyName))
            // 欄位名稱為鍵，所有訊息為值
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        throw AppException.Validation("輸入資料有誤", fieldErrors); // 擲回 400，並附上各欄位的錯誤
    }
}
