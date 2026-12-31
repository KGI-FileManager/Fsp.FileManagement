// ============================================================================
// 檔案：src/store/snackbar.ts
// 用途：存放全站的短暫通知，例如「上傳完成」。任何頁面都能呼叫 show 顯示通知。
// 說明：新的通知會取代舊的，避免排隊
// 使用：SnackbarAlert.vue 顯示，各頁面呼叫
// 注意：一次只會顯示一則
// ============================================================================

import { defineStore } from "pinia"; // 建立共用狀態
import { ref } from "vue"; // 建立會自動更新畫面的變數
import type { AlertType } from "@/constants/alertMessages"; // 訊息種類

/** 一則通知。 */
interface Notice {
  id: number; // 編號；每則不同，讓畫面知道換了新的通知
  text: string; // 顯示的文字
  color: AlertType; // 訊息種類，決定顏色
}

export const useSnackbarStore = defineStore("snackbar", () => { // 建立名為 snackbar 的共用狀態
  const notice = ref<Notice | null>(null); // 目前的通知；沒有時為 null

  /** 顯示通知；新的會立刻取代舊的，使用者才能馬上看到最新結果。 */
  function show(text: string, color: AlertType = "info"): void {
    notice.value = { id: (notice.value?.id ?? 0) + 1, text, color }; // 編號加 1，視為新的通知
  }

  /** 關閉通知。 */
  function hide(): void {
    notice.value = null; // 清除目前的通知
  }

  return { notice, show, hide }; // 提供給其他檔案使用
});
