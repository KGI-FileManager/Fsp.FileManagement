<!--
  檔案：src/modules/documents/components/PreviewDialog.vue
  用途：預覽文件的彈窗（人員三）。瀏覽器只能直接顯示 PDF 與圖片，其他類型會提示使用者下載。
  說明：先取得檔案內容，再產生瀏覽器可以顯示的暫時網址
  使用：DocumentsPage.vue
  注意：關閉時要釋放暫時網址，避免占用記憶體
-->
<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from "vue"; // Vue 的基本功能
import AlertMessage from "@/components/ui/AlertMessage.vue"; // 錯誤訊息
import BaseDialog from "@/components/ui/BaseDialog.vue"; // 共用的彈窗外框
import LoadingIndicator from "@/components/ui/LoadingIndicator.vue"; // 載入中圖示
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式
import { previewDocument } from "../services/shareService"; // 預覽邏輯
import type { DocumentItem } from "../types"; // 資料格式

const props = defineProps<{ // 由父層傳入的資料
  document: DocumentItem; // 要預覽的文件
}>();

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者關閉彈窗
}>();

const error = ref<ViewError | null>(null); // 載入失敗的訊息
const url = ref(""); // 檔案內容的暫時網址；尚未載入時為空字串
const contentType = ref(""); // 檔案類型，由後端回應的 Content-Type 決定
let closed = false; // 彈窗是否已關閉

const isPdf = computed(() => contentType.value === "application/pdf"); // 是否為 PDF
const isImage = computed(() => ["image/jpeg", "image/png"].includes(contentType.value)); // 是否為可顯示的圖片

/** 載入檔案內容。 */
async function load(): Promise<void> {
  error.value = null; // 清除上次的錯誤
  const result = await previewDocument(props.document.documentId); // 呼叫 service
  if (closed) return; // 載入期間已關閉彈窗，不再處理

  if (!result.ok) { // 處理失敗的情況
    error.value = result.error; // 失敗：顯示訊息
    return; // 結束，不再往下
  }

  contentType.value = result.data.type; // 記住檔案類型
  url.value = URL.createObjectURL(result.data); // 建立瀏覽器可以顯示的暫時網址
}

onMounted(load); // 彈窗出現後立即載入

// 彈窗關閉時執行。
onUnmounted(() => {
  closed = true; // 標記為已關閉
  if (url.value) URL.revokeObjectURL(url.value); // 釋放檔案占用的記憶體
});
</script>

<template>
  <!-- 彈窗外框，寬度較大以便閱讀 -->
  <BaseDialog :title="`預覽：${document.name}`" :width="960" @close="emit('close')">
    <!-- 情況一：載入失敗，可以重試 -->
    <template v-if="error">
      <!-- 顯示失敗原因 -->
      <AlertMessage :type="error.type" :text="error.text" />
      <!-- 失敗時可以再試一次 -->
      <v-btn color="primary" @click="load">重新載入</v-btn>
    </template>
    <!-- 情況二：正在載入 -->
    <LoadingIndicator v-else-if="!url" />
    <!-- 情況三：PDF，使用瀏覽器內建的檢視器；70vh 代表畫面高度的七成 -->
    <iframe v-else-if="isPdf" :src="url" :title="document.name" style="width: 100%; height: 70vh; border: 0" />
    <!-- 情況四：圖片，超出寬度時自動縮小 -->
    <img v-else-if="isImage" :src="url" :alt="document.name" style="max-width: 100%" />
    <!-- 情況五：Word、Excel 等無法直接顯示的類型 -->
    <AlertMessage v-else type="info" text="此類型無法直接預覽，請下載後查看。" />
  </BaseDialog>
</template>
