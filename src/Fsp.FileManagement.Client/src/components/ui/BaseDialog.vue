<!--
  檔案：src/components/ui/BaseDialog.vue
  用途：所有彈窗共用的外框，統一標題、關閉按鈕與寬度。內容由使用它的元件提供。
  　　　使用方式：父層以 v-if 控制是否出現，並在收到 close 時把它移除。
  說明：統一標題列、內容捲動與按鈕區，並在處理中禁止關閉
  使用：所有功能彈窗
  注意：只放外觀，不可加入任何業務邏輯
-->
<script setup lang="ts">
withDefaults( // 為沒有傳入的項目設定預設值
  defineProps<{ // 由父層傳入的資料
    title: string; // 彈窗標題
    width?: number; // 最大寬度（像素）
    busy?: boolean; // 是否正在處理；處理中不可關閉
  }>(),
  { width: 640, busy: false }, // 沒有指定時的預設值
);

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者要關閉彈窗
}>();
</script>

<!-- persistent 為 true 時，按 Esc 或點擊外側都不會關閉 -->
<template>
  <!-- 彈窗本體；按 Esc 或點擊外側時通知父層關閉 -->
  <v-dialog :model-value="true" :max-width="width" :persistent="busy" scrollable @update:model-value="emit('close')">
    <!-- 彈窗本體 -->
    <v-card>
      <!-- 標題列 -->
      <v-card-title class="d-flex align-center">
        <!-- 標題太長時以 … 顯示 -->
        <span class="text-truncate">{{ title }}</span>
        <!-- 把關閉按鈕推到最右邊 -->
        <v-spacer />
        <!-- 右上角的關閉按鈕 -->
        <v-btn icon="mdi-close" variant="text" size="small" aria-label="關閉" :disabled="busy" @click="emit('close')" />
      </v-card-title>
      <!-- 分隔線 -->
      <v-divider />
      <!-- 內容區，由使用它的元件填入 -->
      <v-card-text>
        <!-- 由使用這個元件的地方填入內容 -->
        <slot />
      </v-card-text>
      <!-- 有提供按鈕時才顯示下方的按鈕區 -->
      <template v-if="$slots.actions">
        <!-- 分隔線 -->
        <v-divider />
        <!-- 按鈕區，靠右排列 -->
        <v-card-actions class="justify-end">
          <!-- 由使用這個元件的地方填入按鈕 -->
          <slot name="actions" />
        </v-card-actions>
      </template>
    </v-card>
  </v-dialog>
</template>
