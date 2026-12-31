<!--
  檔案：src/modules/documents/components/UploadDialog.vue
  用途：上傳文件的彈窗（人員一）。開啟時先取得上傳規則，再讓使用者填寫並上傳。
  說明：選擇檔案時先檢查副檔名、大小、數量與總容量，不符合就不能送出
  使用：DocumentsPage.vue
  注意：前端檢查只是提早提醒，後端仍會再檢查一次
-->
<script setup lang="ts">
import { computed, onMounted, ref, watch } from "vue"; // Vue 的基本功能
import { createId } from "@/api/client"; // 產生不重複的識別碼
import AlertMessage from "@/components/ui/AlertMessage.vue"; // 錯誤訊息
import BaseDialog from "@/components/ui/BaseDialog.vue"; // 共用的彈窗外框
import LoadingIndicator from "@/components/ui/LoadingIndicator.vue"; // 載入中圖示
import { businessTypes } from "@/constants/businessTypes"; // 業務種類選項
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式
import { useSnackbarStore } from "@/store/snackbar"; // 短暫通知
import { formatFileSize } from "@/utils/fileUtils"; // 檔案大小顯示
import { checkFiles, loadUploadRules, uploadDocuments } from "../services/uploadService"; // 上傳邏輯
import type { UploadForm, UploadRules } from "../types"; // 資料格式

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者關閉彈窗
  uploaded: []; // 上傳成功
}>();

const snackbar = useSnackbarStore(); // 短暫通知
const rules = ref<UploadRules | null>(null); // 後端的上傳規則；尚未取得時為 null
const form = ref<UploadForm>({ businessType: null, businessNumber: "", files: [] }); // 使用者填寫的內容
const error = ref<ViewError | null>(null); // 取得規則或上傳失敗的訊息
const uploading = ref(false); // 是否正在上傳
let idempotencyKey = createId(); // 這次上傳的識別碼；失敗後重試會沿用

const fileErrors = computed(() => (rules.value ? checkFiles(form.value.files, rules.value) : [])); // 檔案的問題
const totalSize = computed(() => form.value.files.reduce((total, file) => total + file.size, 0)); // 檔案總大小

/** 欄位都填寫，而且檔案沒有問題，才可以上傳。 */
const canSubmit = computed(
  () => // 以下條件全部成立才是 true
    form.value.businessType !== null && // 已選擇業務種類
    form.value.businessNumber.trim() !== "" && // 已填寫流水號
    form.value.files.length > 0 && // 至少一個檔案
    fileErrors.value.length === 0, // 檔案都符合規則
);

/** 選取檔案時顯示的規則說明。 */
const hint = computed(() => {
  if (!rules.value) return ""; // 尚未取得規則
  const { allowedExtensions, maxFileCount, maxFileSizeBytes, maxTotalSizeBytes } = rules.value; // 取出各項規則
  const total = maxTotalSizeBytes ? `，合計 ${formatFileSize(maxTotalSizeBytes)}` : ""; // 有總容量規則才顯示
  return `${allowedExtensions.join("、")}；最多 ${maxFileCount} 個，單檔 ${formatFileSize(maxFileSizeBytes)}${total}`; // 組成說明
});

/** 取得上傳規則。 */
async function loadRules(): Promise<void> {
  error.value = null; // 清除上次的錯誤
  const result = await loadUploadRules(); // 呼叫 service
  if (result.ok) rules.value = result.data; // 成功：顯示表單
  else error.value = result.error; // 失敗：顯示訊息
}

/** 移除一個已選取的檔案。 */
function removeFile(index: number): void {
  form.value.files = form.value.files.filter((_, position) => position !== index); // 保留其他檔案
}

/** 送出上傳。 */
async function submit(): Promise<void> {
  if (!canSubmit.value || uploading.value) return; // 內容不完整或正在上傳時不處理
  uploading.value = true; // 顯示處理中
  error.value = null; // 清除上次的錯誤
  const result = await uploadDocuments(form.value, idempotencyKey); // 呼叫 service
  uploading.value = false; // 結束處理

  if (!result.ok) { // 處理失敗的情況
    error.value = result.error; // 失敗：保留內容，讓使用者修正或重試
    return; // 結束，不再往下
  }

  snackbar.show("上傳完成", "success"); // 顯示成功通知
  emit("uploaded"); // 通知主頁面關閉彈窗並重新查詢
}

// 內容改變就是另一次上傳，要換新的識別碼；deep 代表物件裡的欄位改變也算。
watch(form, () => (idempotencyKey = createId()), { deep: true });

onMounted(loadRules); // 彈窗出現後立即取得規則
</script>

<template>
  <!-- 彈窗外框；執行中時不能關閉 -->
  <BaseDialog title="上傳文件" :busy="uploading" @close="emit('close')">
    <!-- 錯誤訊息 -->
    <AlertMessage v-if="error" :type="error.type" :text="error.text" />

    <!-- 取得規則後才顯示表單 -->
    <v-form v-if="rules" id="upload-form" @submit.prevent="submit">
      <!-- 業務種類 -->
      <v-select v-model="form.businessType" :items="businessTypes" label="業務種類" :disabled="uploading" />
      <!-- 業務流水號：長度上限須與後端一致 -->
      <v-text-field v-model="form.businessNumber" label="業務流水號" maxlength="100" :disabled="uploading" />
      <!-- 選取檔案：accept 只是讓選檔視窗優先顯示符合的類型；重新選取會取代原本的檔案 -->
      <v-file-input
        v-model="form.files"
        multiple
        label="選擇檔案"
        :accept="rules.allowedExtensions.join(',')"
        :hint="hint"
        persistent-hint
        :error-messages="fileErrors"
        :max-errors="10"
        :disabled="uploading"
      />

      <!-- 已選取的檔案 -->
      <v-list v-if="form.files.length > 0" density="compact" class="mt-2">
        <!-- 檔案數量與總大小 -->
        <v-list-subheader>已選取 {{ form.files.length }} 個，共 {{ formatFileSize(totalSize) }}</v-list-subheader>
        <!-- 每個檔案一列 -->
        <v-list-item
          v-for="(file, index) in form.files"
          :key="`${index}-${file.name}`"
          :title="file.name"
          :subtitle="formatFileSize(file.size)"
        >
          <!-- 右側的移除按鈕 -->
          <template #append>
            <!-- 移除這個檔案 -->
            <v-btn
              icon="mdi-close"
              variant="text"
              size="small"
              :aria-label="`移除 ${file.name}`"
              :disabled="uploading"
              @click="removeFile(index)"
            />
          </template>
        </v-list-item>
      </v-list>
    </v-form>
    <!-- 規則取得失敗，可以重試 -->
    <v-btn v-else-if="error" color="primary" @click="loadRules">重新載入</v-btn>
    <!-- 正在取得規則 -->
    <LoadingIndicator v-else />

    <!-- 下方按鈕 -->
    <template #actions>
      <!-- 取消；上傳中不可按 -->
      <v-btn :disabled="uploading" @click="emit('close')">取消</v-btn>
      <!-- form 屬性指定要送出哪個表單，因為按鈕在表單外面 -->
      <v-btn
        type="submit"
        form="upload-form"
        color="primary"
        variant="flat"
        :loading="uploading"
        :disabled="!canSubmit"
      >
        上傳
      </v-btn>
    </template>
  </BaseDialog>
</template>
