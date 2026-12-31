// ============================================================================
// 檔案：FileValidator.cs
// 用途：檢查單一檔案的副檔名、大小與實際內容
// 說明：除了副檔名，也會讀取檔案開頭的位元組，避免把 .exe 改名成 .pdf 上傳
// 使用：人員一與人員二透過 IFileValidator 使用
// 注意：允許新的副檔名時，除了設定檔，也要在這裡加上檔案開頭的內容
// ============================================================================

using Fsp.FileManagement.Api.Common.Abstractions; // 後端共用的介面
using Fsp.FileManagement.Api.Common.Configuration; // 後端共用的設定類別
using Microsoft.Extensions.Options; // 以類別讀取設定

namespace Fsp.FileManagement.Api.Common.Files; // 命名空間，對應檔案所在的資料夾

/// <summary>
/// 以副檔名白名單、大小與檔案簽章檢核檔案。
/// </summary>
public sealed class FileValidator : IFileValidator
{
    private static readonly byte[] _zipSignature = [0x50, 0x4B, 0x03, 0x04]; // ZIP 檔案開頭的固定內容（PK）

    // Office 檔只確認為 ZIP 容器，不分辨 docx、xlsx、pptx 的內部結構。
    private static readonly Dictionary<string, byte[]> _signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = [0x25, 0x50, 0x44, 0x46], // PDF 檔案開頭為 %PDF
        [".png"] = [0x89, 0x50, 0x4E, 0x47], // PNG 檔案的開頭
        [".jpg"] = [0xFF, 0xD8, 0xFF], // JPG 檔案的開頭
        [".jpeg"] = [0xFF, 0xD8, 0xFF], // 與 JPG 相同
        [".docx"] = _zipSignature, // 新版 Word 其實是 ZIP 檔
        [".xlsx"] = _zipSignature, // 新版 Excel 其實是 ZIP 檔
        [".pptx"] = _zipSignature // 新版 PowerPoint 其實是 ZIP 檔
    };

    private readonly FileRuleOptions _rules; // 上傳規則設定

    /// <summary>初始化 <see cref="FileValidator"/> 的新執行個體。</summary>
    /// <param name="options">檔案規則組態。</param>
    public FileValidator(IOptions<FileRuleOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options); // 沒有提供設定時立即報錯，避免之後才出現難以追查的錯誤
        _rules = options.Value; // 取出設定值並保存
    }

    /// <inheritdoc />
    public async Task<string?> ValidateAsync(
        string fileName, Stream content, CancellationToken cancellationToken = default) // 檔名、檔案內容與取消標記
    {
        ArgumentNullException.ThrowIfNull(content); // 沒有提供檔案內容時立即報錯
        string extension = Path.GetExtension(fileName); // 取得副檔名，包含句點

        if (!_rules.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase)) // 副檔名不在允許清單；不分大小寫
        {
            return $"{fileName}：不允許的檔案類型"; // 回傳錯誤訊息
        }

        if (content.Length == 0) // 檔案沒有內容
        {
            return $"{fileName}：檔案是空的"; // 回傳錯誤訊息
        }

        if (content.Length > _rules.MaxFileSizeBytes) // 檔案超過單檔上限
        {
            return $"{fileName}：超過單檔大小上限"; // 回傳錯誤訊息
        }

        // 白名單新增了副檔名卻沒有對應簽章時，寧可擋下。
        if (!_signatures.TryGetValue(extension, out byte[]? signature))
        {
            return $"{fileName}：尚未支援此類型的內容檢查"; // 回傳錯誤訊息，提醒開發者補上簽章
        }

        var header = new byte[signature.Length]; // 準備存放檔案開頭的內容
        content.Position = 0; // 回到檔案開頭，之後的程式才能完整讀取
        int readCount = await content.ReadAtLeastAsync( // 讀取檔案開頭的幾個位元組
            header, header.Length, throwOnEndOfStream: false, cancellationToken); // 檔案太短時不報錯，由下一行判斷
        content.Position = 0; // 回到檔案開頭，之後的程式才能完整讀取

        bool isMatched = readCount == signature.Length && header.SequenceEqual(signature); // 讀到的長度與內容都要和簽章相同
        return isMatched ? null : $"{fileName}：檔案內容與副檔名不符"; // 通過時回傳 null，否則回傳錯誤訊息
    }
}
