<!--
  檔案：src/components/ui/LoadingIndicator.vue
  用途：等待 API 回應時顯示的轉圈圖示。只有畫面，沒有程式邏輯。
  說明：統一全站的載入樣式
  使用：各頁面與彈窗
  注意：沒有參數，直接放入即可
-->
<!-- role 與 aria-label 讓螢幕報讀軟體知道正在載入 -->
<template>
  <!-- 置中顯示 -->
  <div class="d-flex justify-center pa-8" role="status" aria-label="載入中">
    <!-- indeterminate 代表不知道還要多久，持續轉圈 -->
    <v-progress-circular indeterminate color="primary" />
  </div>
</template>
