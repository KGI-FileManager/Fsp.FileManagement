<!--
  檔案：src/modules/documents/components/DocumentSearchFilter.vue
  用途：文件的查詢條件（人員三）。按下查詢後，把條件交給 DocumentsPage 處理。
  說明：輸入時只修改暫存的條件，按下查詢才會真正送出
  使用：DocumentsPage.vue
  注意：新增條件時，types.ts、shareService.ts 與後端 SearchDocumentsRequest 要一起修改
-->
<script setup lang="ts">
import { computed, ref } from "vue"; // Vue 的基本功能
import { businessTypes } from "@/constants/businessTypes"; // 業務種類選項
import { createEmptyFilters } from "../services/shareService"; // 建立空白條件
import type { DocumentFilters } from "../types"; // 查詢條件的格式

defineProps<{ // 由父層傳入的資料
  loading: boolean; // 是否正在查詢；查詢中不可重複按
}>();

const emit = defineEmits<{ // 通知父層的事件
  search: [filters: DocumentFilters]; // 使用者要查詢
}>();

const draft = ref<DocumentFilters>(createEmptyFilters()); // 使用者正在輸入、尚未套用的條件

/** 起日晚於迄日時的提示；沒有問題時為空字串。 */
const dateError = computed(() => {
  const { createdFrom, createdTo } = draft.value; // 取出兩個日期
  return createdFrom && createdTo && createdFrom > createdTo ? "起日不可晚於迄日" : ""; // 格式固定為年-月-日，可直接比較
});

/** 送出查詢。 */
function search(): void {
  if (dateError.value) return; // 日期有誤時不查詢
  emit("search", { ...draft.value }); // 複製一份再送出，之後繼續輸入不會影響目前的結果
}

/** 清除所有條件並重新查詢。 */
function reset(): void {
  draft.value = createEmptyFilters(); // 恢復成空白條件
  search(); // 立即查詢全部
}
</script>

<!-- 使用 form，按 Enter 也能查詢；prevent 避免瀏覽器重新載入網頁 -->
<template>
  <!-- 查詢條件的外框 -->
  <v-card class="mb-4">
    <!-- 按 Enter 或查詢按鈕時執行 search -->
    <v-form @submit.prevent="search">
      <!-- 輸入欄位區 -->
      <v-card-text>
        <!-- 手機一欄、平板兩欄、電腦三欄 -->
        <v-row dense>
          <!-- 文件名稱 -->
          <v-col cols="12" sm="6" md="4">
            <!-- 輸入文件名稱 -->
            <v-text-field v-model="draft.name" label="文件名稱" density="compact" hide-details />
          </v-col>
          <!-- 業務種類：可以清除 -->
          <v-col cols="12" sm="6" md="4">
            <!-- 選擇業務種類 -->
            <v-select
              v-model="draft.businessType"
              :items="businessTypes"
              label="業務種類"
              density="compact"
              hide-details
              clearable
            />
          </v-col>
          <!-- 業務流水號 -->
          <v-col cols="12" sm="6" md="4">
            <!-- 輸入業務流水號 -->
            <v-text-field v-model="draft.businessNumber" label="業務流水號" density="compact" hide-details />
          </v-col>
          <!-- 建立日期起日 -->
          <v-col cols="12" sm="6" md="4">
            <!-- 建立日期：起 -->
            <v-text-field
              v-model="draft.createdFrom"
              type="date"
              label="建立日期（起）"
              density="compact"
              hide-details="auto"
            />
          </v-col>
          <!-- 建立日期迄日：日期有誤時在這裡顯示提示 -->
          <v-col cols="12" sm="6" md="4">
            <!-- 建立日期：迄 -->
            <v-text-field
              v-model="draft.createdTo"
              type="date"
              label="建立日期（迄）"
              density="compact"
              hide-details="auto"
              :error-messages="dateError"
            />
          </v-col>
          <!-- 按鈕 -->
          <v-col cols="12" sm="6" md="4" class="d-flex justify-end align-start ga-2">
            <!-- 清除條件 -->
            <v-btn variant="outlined" :disabled="loading" @click="reset">重設</v-btn>
            <!-- type="submit" 會觸發 form 的 submit -->
            <v-btn type="submit" color="primary" prepend-icon="mdi-magnify" :disabled="loading">查詢</v-btn>
          </v-col>
        </v-row>
      </v-card-text>
    </v-form>
  </v-card>
</template>
