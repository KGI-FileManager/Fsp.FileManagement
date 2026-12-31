<!--
  檔案：src/modules/documents/components/VersionDialog.vue
  用途：版本管理的彈窗（人員二），可以查看版本、下載、刪除指定版本與上傳新版本。
  說明：各區塊依功能編號顯示，目前只有主管具有這些功能
  使用：DocumentsPage.vue
  注意：刪除只針對選取的版本；刪除最後一個版本時，整份文件會一起移除
-->
<script setup lang="ts">
import { computed, onMounted, ref } from "vue"; // Vue 的基本功能
import AlertMessage from "@/components/ui/AlertMessage.vue"; // 錯誤訊息
import BaseDialog from "@/components/ui/BaseDialog.vue"; // 共用的彈窗外框
import ConfirmDialog from "@/components/ui/ConfirmDialog.vue"; // 確認視窗
import LoadingIndicator from "@/components/ui/LoadingIndicator.vue"; // 載入中圖示
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式
import { functionIds } from "@/constants/functionIds"; // 功能編號
import { useSessionStore } from "@/store/session"; // 登入身分與權限
import { useSnackbarStore } from "@/store/snackbar"; // 短暫通知
import { saveFile } from "@/utils/fileUtils"; // 存成檔案
import { deleteVersion, downloadVersion, loadVersions, uploadVersion } from "../services/editService"; // 版本邏輯
import type { DocumentItem, DocumentVersion } from "../types"; // 資料格式

const props = defineProps<{ // 由父層傳入的資料
  document: DocumentItem; // 要管理的文件
}>();

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者關閉彈窗
  changed: []; // 已新增或刪除版本，主頁面需要重新查詢
}>();

const session = useSessionStore(); // 目前登入的人
const snackbar = useSnackbarStore(); // 短暫通知
const versions = ref<DocumentVersion[]>([]); // 版本清單
const loading = ref(true); // 是否正在載入
const error = ref<ViewError | null>(null); // 載入失敗的訊息
const newFile = ref<File | null>(null); // 準備上傳的新版本
const uploading = ref(false); // 是否正在上傳
const deleteTarget = ref<DocumentVersion | null>(null); // 準備刪除的版本；有值時顯示確認視窗
const deleting = ref(false); // 是否正在刪除

/** 刪除前的提醒；刪除最後一個版本時，文件會一起消失，要特別說明。 */
const deleteText = computed(() => {
  const name = `v${deleteTarget.value?.versionNumber}`; // 要刪除的版本，例如 v2
  if (versions.value.length === 1) return `${name} 是最後一個版本，刪除後整份文件也會從清單移除。確定要刪除嗎？`; // 最後一個版本
  return `確定要刪除 ${name} 嗎？其他版本不受影響。`; // 還有其他版本
});

/** 載入版本清單。 */
async function load(): Promise<void> {
  loading.value = true; // 顯示載入中
  error.value = null; // 清除上次的錯誤
  const result = await loadVersions(props.document.documentId); // 呼叫 service
  if (result.ok) versions.value = result.data; // 成功：更新清單
  else error.value = result.error; // 失敗：顯示訊息
  loading.value = false; // 結束載入
}

/** 下載指定的版本。 */
async function download(version: DocumentVersion): Promise<void> {
  const result = await downloadVersion(props.document.documentId, version.versionNumber); // 取得檔案內容
  if (result.ok) saveFile(result.data, version.originalName); // 成功：存成檔案
  else snackbar.show(result.error.text, result.error.type); // 失敗：顯示通知
}

/** 上傳新版本；檔案類型與大小由後端檢查。 */
async function upload(): Promise<void> {
  if (!newFile.value || uploading.value) return; // 沒有檔案或正在上傳時不處理
  uploading.value = true; // 顯示處理中
  const result = await uploadVersion(props.document.documentId, newFile.value); // 呼叫 service
  uploading.value = false; // 結束處理

  if (!result.ok) { // 處理失敗的情況
    snackbar.show(result.error.text, result.error.type); // 失敗：保留檔案，讓使用者重試
    return; // 結束，不再往下
  }

  snackbar.show("新版本已上傳", "success"); // 顯示成功通知
  newFile.value = null; // 清除已上傳的檔案
  emit("changed"); // 通知主頁面更新目前版本號
  void load(); // 重新載入版本清單
}

/** 使用者確認後刪除指定的版本。 */
async function confirmDelete(version: DocumentVersion): Promise<void> {
  const isLast = versions.value.length === 1; // 先記住是不是最後一個版本
  deleting.value = true; // 顯示處理中，避免重複點擊
  const result = await deleteVersion(props.document.documentId, version.versionNumber); // 呼叫 service
  deleting.value = false; // 結束處理

  if (!result.ok) { // 處理失敗的情況
    snackbar.show(result.error.text, result.error.type); // 失敗：保留視窗，讓使用者重試或取消
    return; // 結束，不再往下
  }

  snackbar.show(`已刪除 v${version.versionNumber}`, "success"); // 顯示成功通知
  deleteTarget.value = null; // 關閉確認視窗
  emit("changed"); // 通知主頁面更新清單
  if (isLast) emit("close"); // 文件已不存在，關閉版本管理
  else void load(); // 還有其他版本，重新載入版本清單
}

onMounted(load); // 彈窗出現後立即載入
</script>

<template>
  <!-- 彈窗外框；執行中時不能關閉 -->
  <BaseDialog :title="`版本管理：${document.name}`" :busy="uploading" @close="emit('close')">
    <!-- 上傳新版本：有功能的人才看得到 -->
    <div v-if="session.can(functionIds.uploadVersion)" class="d-flex align-center ga-2 mb-4">
      <!-- 選取一個檔案 -->
      <v-file-input v-model="newFile" label="選擇新版本" density="compact" hide-details :disabled="uploading" />
      <!-- 選取檔案後才能按 -->
      <v-btn color="primary" :loading="uploading" :disabled="!newFile" @click="upload">上傳新版本</v-btn>
    </div>

    <!-- 情況一：正在載入 -->
    <LoadingIndicator v-if="loading" />
    <!-- 情況二：載入失敗，可以重試 -->
    <template v-else-if="error">
      <!-- 顯示失敗原因 -->
      <AlertMessage :type="error.type" :text="error.text" />
      <!-- 失敗時可以再試一次 -->
      <v-btn color="primary" @click="load">重新載入</v-btn>
    </template>
    <!-- 情況三：沒有版本資料 -->
    <p v-else-if="versions.length === 0" class="text-center py-4">沒有版本資料</p>
    <!-- 情況四：顯示版本清單 -->
    <v-list v-else>
      <!-- 每個版本一列 -->
      <v-list-item v-for="version in versions" :key="version.versionNumber" class="px-0">
        <!-- 檔名：太長時換行，不會被切掉 -->
        <v-list-item-title class="text-wrap text-break">
          v{{ version.versionNumber }}　{{ version.originalName }}
          <!-- 第一筆是最新版本 -->
          <v-chip v-if="version.versionNumber === versions[0]?.versionNumber" size="x-small" color="primary">目前版本</v-chip>
        </v-list-item-title>
        <!-- 上傳的人與時間 -->
        <v-list-item-subtitle>{{ version.createdByName }}，{{ version.createdAt }}</v-list-item-subtitle>
        <!-- 右側的按鈕：依權限顯示 -->
        <template #append>
          <!-- 下載這個版本 -->
          <v-btn
            v-if="session.can(functionIds.downloadHistoryVersion)"
            variant="text"
            color="primary"
            size="small"
            @click="download(version)"
          >
            下載
          </v-btn>
          <!-- 刪除這個版本；先開啟確認視窗 -->
          <v-btn
            v-if="session.can(functionIds.deleteVersion)"
            variant="text"
            color="error"
            size="small"
            @click="deleteTarget = version"
          >
            刪除
          </v-btn>
        </template>
      </v-list-item>
    </v-list>

    <!-- 刪除前的確認視窗 -->
    <ConfirmDialog
      v-if="deleteTarget"
      title="刪除版本"
      :text="deleteText"
      confirm-text="刪除"
      :busy="deleting"
      @close="deleteTarget = null"
      @confirm="confirmDelete(deleteTarget)"
    />
  </BaseDialog>
</template>
