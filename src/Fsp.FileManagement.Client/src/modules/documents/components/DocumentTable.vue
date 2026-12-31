<!--
  檔案：src/modules/documents/components/DocumentTable.vue
  用途：文件清單（人員三）。只負責顯示資料與按鈕，按下後通知 DocumentsPage 處理。
  　　　寬螢幕使用表格，窄螢幕改成一份文件一張卡片，因此任何寬度都不會出現橫向卷軸。
  說明：按鈕集中在 buttons 清單，依功能編號決定是否顯示
  使用：DocumentsPage.vue
  注意：新增按鈕時，在 buttons 加一筆，再由 DocumentsPage 處理
-->
<script setup lang="ts">
import { computed } from "vue"; // 自動計算的值
import { useDisplay } from "vuetify"; // 取得目前的畫面寬度
import { functionIds } from "@/constants/functionIds"; // 功能編號
import { useSessionStore } from "@/store/session"; // 登入身分與權限
import type { DocumentAction, DocumentItem } from "../types"; // 資料格式

defineProps<{ // 由父層傳入的資料
  documents: DocumentItem[]; // 這一頁的文件
  totalCount: number; // 符合條件的總筆數
}>();

const emit = defineEmits<{ // 通知父層的事件
  select: [name: DocumentAction, document: DocumentItem]; // 使用者按了哪個操作、哪一份文件
}>();

const session = useSessionStore(); // 目前登入的人
const { width } = useDisplay(); // 畫面寬度（像素），改變視窗大小時會自動更新
const useTable = computed(() => width.value >= 900); // 900 像素以上才放得下表格

/** 所有操作按鈕；要新增按鈕時在這裡加一列。刪除放在版本管理裡，因為是針對特定版本。 */
const buttons: { name: DocumentAction; label: string; functionId: number }[] = [
  { name: "preview", label: "預覽", functionId: functionIds.previewDocument }, // 人員三
  { name: "download", label: "下載", functionId: functionIds.downloadDocument }, // 人員三
  { name: "version", label: "版本", functionId: functionIds.getVersions }, // 人員二
  { name: "share", label: "分享", functionId: functionIds.createShare }, // 人員三
];

/** 只留下目前登入的人可以使用的按鈕。 */
const visibleButtons = computed(() => buttons.filter((button) => session.can(button.functionId)));
</script>

<template>
  <!-- 清單的外框 -->
  <v-card>
    <!-- 標題與總筆數 -->
    <v-card-title class="text-subtitle-1">文件清單（{{ totalCount }} 筆）</v-card-title>
    <!-- 情況一：沒有資料 -->
    <v-card-text v-if="documents.length === 0" class="text-center py-8">查無符合條件的文件</v-card-text>

    <!-- 情況二：寬螢幕使用表格 -->
    <v-table v-else-if="useTable" class="document-table">
      <!-- 欄位名稱；沒有設定寬度的「文件名稱」會使用剩下的空間 -->
      <thead>
        <!-- 標題列 -->
        <tr>
          <!-- 欄位標題：使用剩餘的寬度 -->
          <th>文件名稱</th>
          <!-- 欄位標題：業務資料 -->
          <th style="width: 150px">業務種類／流水號</th>
          <!-- 欄位標題：目前版本 -->
          <th style="width: 70px">版本</th>
          <!-- 欄位標題：建立資訊 -->
          <th style="width: 190px">建立人／時間</th>
          <!-- 欄位標題：操作按鈕 -->
          <th style="width: 260px">操作</th>
        </tr>
      </thead>
      <!-- 資料列 -->
      <tbody>
        <!-- 每份文件一列；key 讓 Vue 知道哪一列對應哪份文件 -->
        <tr v-for="document in documents" :key="document.documentId">
          <!-- 文件名稱 -->
          <td>{{ document.name }}</td>
          <!-- 業務種類與流水號，分成兩行 -->
          <td>
            <!-- 業務種類 -->
            <div>{{ document.businessType }}</div>
            <!-- 業務流水號，以較小的文字顯示 -->
            <div class="text-caption text-medium-emphasis">{{ document.businessNumber }}</div>
          </td>
          <!-- 目前版本 -->
          <td>v{{ document.currentVersion }}</td>
          <!-- 建立人與時間，分成兩行 -->
          <td>
            <!-- 建立人與部門 -->
            <div>{{ document.createdByName }}（{{ document.departmentName }}）</div>
            <!-- 建立時間，以較小的文字顯示 -->
            <div class="text-caption text-medium-emphasis">{{ document.createdAt }}</div>
          </td>
          <!-- 操作按鈕：依權限顯示 -->
          <td>
            <!-- 操作按鈕；只顯示有權限的項目 -->
            <v-btn
              v-for="button in visibleButtons"
              :key="button.name"
              color="primary"
              variant="text"
              size="small"
              @click="emit('select', button.name, document)"
            >
              {{ button.label }}
            </v-btn>
          </td>
        </tr>
      </tbody>
    </v-table>

    <!-- 情況三：窄螢幕使用卡片，由上往下排列 -->
    <template v-else>
      <!-- 每份文件一個區塊 -->
      <div v-for="document in documents" :key="document.documentId">
        <!-- 分隔線 -->
        <v-divider />
        <!-- 一張卡片的內容 -->
        <div class="pa-4">
          <!-- 文件名稱與版本 -->
          <div class="font-weight-medium document-name">{{ document.name }}（v{{ document.currentVersion }}）</div>
          <!-- 業務種類與流水號 -->
          <div class="text-body-2">{{ document.businessType }}　{{ document.businessNumber }}</div>
          <!-- 建立人與時間 -->
          <div class="text-caption text-medium-emphasis">
            {{ document.createdByName }}（{{ document.departmentName }}）　{{ document.createdAt }}
          </div>
          <!-- 操作按鈕：放不下時自動換行 -->
          <div class="d-flex flex-wrap ga-2 mt-2">
            <!-- 操作按鈕；只顯示有權限的項目 -->
            <v-btn
              v-for="button in visibleButtons"
              :key="button.name"
              color="primary"
              variant="tonal"
              size="small"
              @click="emit('select', button.name, document)"
            >
              {{ button.label }}
            </v-btn>
          </div>
        </div>
      </div>
    </template>
  </v-card>
</template>

<!-- scoped 代表這些樣式只影響這個元件；:deep 用來調整 Vuetify 元件內部的樣式 -->
<style scoped>
/* 固定欄位寬度，表格不會因為內容太長而超出畫面 */
.document-table :deep(table) {
  table-layout: fixed; /* 固定欄寬，避免長檔名撐開表格 */
}

/* 很長的英文或數字檔名也要能換行 */
.document-table td,
.document-name { /* 文件名稱 */
  overflow-wrap: anywhere; /* 任何位置都能換行，因此不會出現橫向卷軸 */
}
</style>
