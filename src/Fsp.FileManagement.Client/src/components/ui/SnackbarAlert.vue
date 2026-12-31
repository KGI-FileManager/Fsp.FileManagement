<!--
  檔案：src/components/ui/SnackbarAlert.vue
  用途：在畫面下方顯示短暫通知。只在 AppLayout 放一次，其他頁面呼叫 useSnackbarStore().show() 即可。
  說明：讀取 store 中的通知並顯示，數秒後自動消失
  使用：AppLayout.vue
  注意：重要錯誤不可只用通知，因為它會自動消失
-->
<script setup lang="ts">
import { useSnackbarStore } from "@/store/snackbar"; // 存放通知的地方

const snackbar = useSnackbarStore(); // 取得目前的通知
</script>

<!-- 顯示 3 秒（3000 毫秒）後自動關閉；key 改變時會重新計時 -->
<template>
  <!-- 通知本體 -->
  <v-snackbar
    v-if="snackbar.notice"
    :key="snackbar.notice.id"
    :model-value="true"
    :text="snackbar.notice.text"
    :color="snackbar.notice.color"
    :timeout="3000"
    @update:model-value="snackbar.hide()"
  />
</template>
