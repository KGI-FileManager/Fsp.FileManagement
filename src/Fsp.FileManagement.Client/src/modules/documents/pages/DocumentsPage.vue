<!--
  檔案：src/modules/documents/pages/DocumentsPage.vue
  用途：文件管理中心的主頁面（人員三維護）。只負責查詢清單、決定開啟哪個彈窗，各功能的細節寫在自己的元件裡。
  　　　這是四個人共用的頁面，修改前請先告知人員三。
  說明：保存查詢條件與清單，並記錄目前開啟哪個彈窗
  使用：網址 / 顯示的頁面
  注意：不要在這裡加入單一功能的細節，避免四個人同時修改同一個檔案
-->
<script setup lang="ts">
import { computed, onMounted, ref } from "vue"; // Vue 的基本功能
import AlertMessage from "@/components/ui/AlertMessage.vue"; // 錯誤訊息
import LoadingIndicator from "@/components/ui/LoadingIndicator.vue"; // 載入中圖示
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式
import { functionIds } from "@/constants/functionIds"; // 功能編號
import { useSessionStore } from "@/store/session"; // 登入身分與權限
import { useSnackbarStore } from "@/store/snackbar"; // 短暫通知
import { saveFile } from "@/utils/fileUtils"; // 存成檔案
import DocumentSearchFilter from "../components/DocumentSearchFilter.vue"; // 人員三：查詢條件
import DocumentTable from "../components/DocumentTable.vue"; // 人員三：文件清單
import PreviewDialog from "../components/PreviewDialog.vue"; // 人員三：預覽
import ShareDialog from "../components/ShareDialog.vue"; // 人員三：分享
import UploadDialog from "../components/UploadDialog.vue"; // 人員一：上傳
import VersionDialog from "../components/VersionDialog.vue"; // 人員二：版本
import { createEmptyFilters, downloadDocument, PAGE_SIZE, searchDocuments } from "../services/shareService"; // 查詢與下載
import type { DocumentAction, DocumentFilters, DocumentItem, DocumentPage } from "../types"; // 資料格式

const session = useSessionStore(); // 目前登入的人
const snackbar = useSnackbarStore(); // 短暫通知

// ----- 文件清單 -----
const filters = ref<DocumentFilters>(createEmptyFilters()); // 目前套用的查詢條件
const pageNumber = ref(1); // 目前頁碼
const page = ref<DocumentPage>({ items: [], totalCount: 0 }); // 查詢結果
const loading = ref(true); // 是否正在查詢
const error = ref<ViewError | null>(null); // 查詢失敗的訊息
const pageCount = computed(() => Math.max(1, Math.ceil(page.value.totalCount / PAGE_SIZE))); // 總頁數，至少一頁

// ----- 彈窗 -----
const uploadOpen = ref(false); // 是否開啟上傳彈窗
const selected = ref<DocumentItem | null>(null); // 目前操作的文件
const action = ref<DocumentAction | null>(null); // 目前的操作，決定開啟哪個彈窗

/** 依目前的條件與頁碼查詢清單。 */
async function load(): Promise<void> {
  loading.value = true; // 顯示載入中
  error.value = null; // 清除上次的錯誤
  const result = await searchDocuments(filters.value, pageNumber.value); // 呼叫 service

  // 刪除最後一頁的唯一一筆後，這一頁會變成空的，因此改查前一頁。
  if (result.ok && result.data.items.length === 0 && pageNumber.value > 1) {
    pageNumber.value -= 1; // 退回前一頁
    return load(); // 重新查詢
  }

  if (result.ok) page.value = result.data; // 成功：更新清單
  else error.value = result.error; // 失敗：顯示訊息
  loading.value = false; // 結束載入
}

/** 套用新的查詢條件，並回到第一頁。 */
function search(newFilters: DocumentFilters): void {
  filters.value = newFilters; // 記住條件，換頁時沿用
  pageNumber.value = 1; // 條件改變後，原本的頁碼可能不存在
  void load(); // 重新查詢；void 代表不需要等待結果
}

/** 使用者按下清單中的操作按鈕。 */
function handleAction(name: DocumentAction, document: DocumentItem): void {
  if (name === "download") { // 按下的是下載
    void download(document); // 下載不需要彈窗，直接執行
    return; // 結束，不再往下
  }
  selected.value = document; // 記住要操作的文件
  action.value = name; // 開啟對應的彈窗
}

/** 關閉目前的彈窗。 */
function closeDialog(): void {
  action.value = null; // 沒有操作
  selected.value = null; // 沒有選取的文件
}

/** 下載文件的目前版本。 */
async function download(document: DocumentItem): Promise<void> {
  const result = await downloadDocument(document.documentId); // 取得檔案內容
  if (result.ok) saveFile(result.data, document.name); // 成功：存成檔案
  else snackbar.show(result.error.text, result.error.type); // 失敗：顯示通知
}

/** 上傳完成。 */
function handleUploaded(): void {
  uploadOpen.value = false; // 關閉上傳彈窗
  pageNumber.value = 1; // 回到第一頁
  void load(); // 重新查詢清單
}

onMounted(load); // 進入頁面後立即查詢
</script>

<template>
  <!-- 標題列 -->
  <div class="d-flex align-center mb-4">
    <!-- 頁面標題 -->
    <h1 class="text-h5">文件管理中心</h1>
    <!-- 把按鈕推到最右邊 -->
    <v-spacer />
    <!-- 上傳按鈕：有上傳功能的人才看得到 -->
    <v-btn
      v-if="session.can(functionIds.uploadDocuments)"
      color="primary"
      prepend-icon="mdi-upload"
      @click="uploadOpen = true"
    >
      上傳文件
    </v-btn>
  </div>

  <!-- 查詢條件 -->
  <DocumentSearchFilter :loading="loading" @search="search" />

  <!-- 情況一：正在查詢 -->
  <LoadingIndicator v-if="loading" />
  <!-- 情況二：查詢失敗，可以重試 -->
  <template v-else-if="error">
    <!-- 顯示失敗原因 -->
    <AlertMessage :type="error.type" :text="error.text" />
    <!-- 失敗時可以再試一次 -->
    <v-btn color="primary" @click="load">重新載入</v-btn>
  </template>
  <!-- 情況三：查詢成功 -->
  <template v-else>
    <!-- 文件清單；沒有資料時由清單元件顯示提示 -->
    <DocumentTable :documents="page.items" :total-count="page.totalCount" @select="handleAction" />
    <!-- 換頁：超過一頁才顯示，換頁後重新查詢 -->
    <v-pagination
      v-if="pageCount > 1"
      v-model="pageNumber"
      :length="pageCount"
      :total-visible="7"
      class="mt-4"
      @update:model-value="load"
    />
  </template>

  <!-- 以下彈窗使用 v-if，每次開啟都是全新的狀態，不會殘留上次輸入的內容 -->
  <!-- 人員一：上傳 -->
  <UploadDialog v-if="uploadOpen" @close="uploadOpen = false" @uploaded="handleUploaded" />
  <!-- 選取文件後才可能出現的彈窗 -->
  <template v-if="selected">
    <!-- 人員二：版本管理；新增或刪除版本後重新查詢清單 -->
    <VersionDialog v-if="action === 'version'" :document="selected" @close="closeDialog" @changed="load" />
    <!-- 人員三：分享 -->
    <ShareDialog v-if="action === 'share'" :document="selected" @close="closeDialog" />
    <!-- 人員三：預覽 -->
    <PreviewDialog v-if="action === 'preview'" :document="selected" @close="closeDialog" />
  </template>
</template>
