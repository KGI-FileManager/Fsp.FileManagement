<!--
  檔案：src/components/ui/AlertMessage.vue
  用途：需要使用者閱讀的訊息，例如載入失敗。短暫的通知請改用 snackbar。
  說明：會一直留在畫面上，依種類顯示不同顏色
  使用：各頁面與彈窗
  注意：需要使用者處理的錯誤使用這個；「已完成」這類通知使用 snackbar
-->
<script setup lang="ts">
import type { AlertType } from "@/constants/alertMessages"; // 訊息種類

defineProps<{ // 由父層傳入的資料
  type: AlertType; // 決定顏色與圖示
  text: string; // 顯示的文字
}>();
</script>

<!-- 使用 Vuetify 的提示框；tonal 為淺色底，mb-4 為下方留白 -->
<template>
  <!-- 依種類顯示不同顏色的訊息 -->
  <v-alert :type="type" :text="text" variant="tonal" class="mb-4" />
</template>
