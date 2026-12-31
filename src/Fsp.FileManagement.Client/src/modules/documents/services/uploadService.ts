// ============================================================================
// 檔案：src/modules/documents/services/uploadService.ts
// 用途：上傳的前端邏輯（人員一），包含檢查檔案、組成表單與處理結果。
// 說明：檢查規則來自後端，不寫死在前端
// 使用：UploadDialog.vue
// 注意：不可在這裡操作畫面，例如開啟通知
// ============================================================================

import { toResult } from "@/api/toResult"; // 統一處理成功與失敗
import type { Result } from "@/types/result"; // 成功或失敗的統一格式
import { formatFileSize, getExtension } from "@/utils/fileUtils"; // 檔案小工具
import * as uploadApi from "../api/uploadApi"; // 上傳 API
import type { UploadForm, UploadRules } from "../types"; // 資料格式

/** 取得上傳規則。 */
export function loadUploadRules(): Promise<Result<UploadRules>> {
  return toResult(() => uploadApi.getUploadRules()); // 呼叫 API 並統一處理結果
}

/** 依後端提供的規則檢查檔案，回傳所有問題；沒有問題時為空陣列。後端仍會再檢查一次。 */
export function checkFiles(files: File[], rules: UploadRules): string[] {
  const errors: string[] = []; // 存放發現的問題

  // 檢查檔案數量。
  if (files.length > rules.maxFileCount) {
    errors.push(`一次最多上傳 ${rules.maxFileCount} 個檔案`); // 記錄問題，繼續檢查其他項目
  }

  const allowed = rules.allowedExtensions.map((extension) => extension.toLowerCase()); // 統一轉成小寫再比較
  // 逐一檢查每個檔案；一個檔案只顯示一個問題。
  for (const file of files) {
    if (!allowed.includes(getExtension(file.name))) { // 檢查副檔名
      errors.push(`${file.name}：不允許的檔案類型`); // 副檔名不在允許清單
    } else if (file.size === 0) { // 檢查是否為空檔案
      errors.push(`${file.name}：檔案是空的`); // 沒有內容
    } else if (file.size > rules.maxFileSizeBytes) { // 檢查單檔大小
      errors.push(`${file.name}：超過單檔上限 ${formatFileSize(rules.maxFileSizeBytes)}`); // 單檔太大
    }
  }

  const totalSize = files.reduce((total, file) => total + file.size, 0); // 加總所有檔案的大小
  // 檢查整批的總容量。
  if (totalSize > rules.maxTotalSizeBytes) {
    errors.push(`檔案總容量不可超過 ${formatFileSize(rules.maxTotalSizeBytes)}`); // 全部加起來太大
  }

  return errors; // 交給畫面顯示
}

/** 上傳文件；重試時必須使用相同的 idempotencyKey。 */
export function uploadDocuments(input: UploadForm, idempotencyKey: string): Promise<Result<void>> {
  const form = new FormData(); // 含檔案的請求要使用 FormData
  form.append("BusinessType", input.businessType ?? ""); // 名稱須與後端 UploadDocumentsRequest 的屬性一致
  form.append("BusinessNumber", input.businessNumber.trim()); // 去除前後空白
  input.files.forEach((file) => form.append("Files", file)); // 同一個名稱可以加入多個檔案
  return toResult(() => uploadApi.uploadDocuments(form, idempotencyKey)); // 呼叫 API 並統一處理結果
}
