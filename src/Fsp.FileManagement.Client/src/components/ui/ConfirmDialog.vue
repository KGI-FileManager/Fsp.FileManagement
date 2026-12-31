<!--
  檔案：src/components/ui/ConfirmDialog.vue
  用途：執行重要操作前的確認視窗，例如刪除版本、撤銷分享。
  說明：只負責詢問，按下確認後通知父層執行
  使用：VersionDialog 與 ShareDialog
  注意：無法復原的操作都要使用，並說明會造成什麼結果
-->
<script setup lang="ts">
import BaseDialog from "./BaseDialog.vue"; // 共用的彈窗外框

defineProps<{ // 由父層傳入的資料
  title: string; // 標題
  text: string; // 要使用者確認的內容
  confirmText: string; // 確認按鈕的文字，例如「刪除」
  busy: boolean; // 是否正在處理
}>();

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者取消
  confirm: []; // 使用者確認
}>();
</script>

<template>
  <!-- 沿用共用彈窗，寬度較小 -->
  <BaseDialog :title="title" :width="440" :busy="busy" @close="emit('close')">
    <!-- 說明文字 -->
    {{ text }}
    <!-- 下方按鈕 -->
    <template #actions>
      <!-- 取消；處理中不可按 -->
      <v-btn :disabled="busy" @click="emit('close')">取消</v-btn>
      <!-- 確認；loading 會顯示轉圈並避免重複點擊 -->
      <v-btn color="error" variant="flat" :loading="busy" @click="emit('confirm')">{{ confirmText }}</v-btn>
    </template>
  </BaseDialog>
</template>
