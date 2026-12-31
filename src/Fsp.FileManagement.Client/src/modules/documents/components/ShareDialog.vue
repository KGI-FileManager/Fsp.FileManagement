<!--
  檔案：src/modules/documents/components/ShareDialog.vue
  用途：分享文件的彈窗（人員三），可以分享給群組、查看分享紀錄與撤銷分享。
  說明：對象是群組編號；建立後重新載入分享紀錄
  使用：DocumentsPage.vue
  注意：能分享多少權限由後端判斷，畫面不可自行放寬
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
import { createShare, loadShareHistory, revokeShare } from "../services/shareService"; // 分享邏輯
import type { DocumentItem, ShareRecord } from "../types"; // 資料格式

const props = defineProps<{ // 由父層傳入的資料
  document: DocumentItem; // 要分享的文件
}>();

const emit = defineEmits<{ // 通知父層的事件
  close: []; // 使用者關閉彈窗
}>();

const session = useSessionStore(); // 目前登入的人
const snackbar = useSnackbarStore(); // 短暫通知
const canViewHistory = session.can(functionIds.getShareHistory); // 是否可以查看分享紀錄

// ----- 建立分享 -----
const groupNumber = ref(""); // 群組編號；目前沒有群組清單 API，因此由使用者輸入
const canPreview = ref(true); // 是否允許預覽
const canDownload = ref(false); // 是否允許下載；預設不允許，避免給太多權限
const expireDate = ref(""); // 到期日；空白代表不限期
const saving = ref(false); // 是否正在分享
const canSubmit = computed(() => groupNumber.value.trim() !== "" && (canPreview.value || canDownload.value)); // 至少給一種權限

// ----- 分享紀錄 -----
const records = ref<ShareRecord[]>([]); // 分享紀錄
const loading = ref(false); // 是否正在載入
const error = ref<ViewError | null>(null); // 載入失敗的訊息
const revokeTarget = ref<ShareRecord | null>(null); // 準備撤銷的紀錄；有值時顯示確認視窗
const revoking = ref(false); // 是否正在撤銷

/** 載入分享紀錄。 */
async function load(): Promise<void> {
  if (!canViewHistory) return; // 沒有功能時不呼叫 API
  loading.value = true; // 顯示載入中
  error.value = null; // 清除上次的錯誤
  const result = await loadShareHistory(props.document.documentId); // 呼叫 service
  if (result.ok) records.value = result.data; // 成功：更新紀錄
  else error.value = result.error; // 失敗：顯示訊息
  loading.value = false; // 結束載入
}

/** 送出分享。 */
async function submit(): Promise<void> {
  if (!canSubmit.value || saving.value) return; // 內容不完整或正在處理時不送出
  saving.value = true; // 顯示處理中
  const result = await createShare( // 呼叫 service
    {
      documentId: props.document.documentId, // 要分享的文件
      groupNumber: groupNumber.value.trim(), // 分享對象
      canPreview: canPreview.value, // 是否可以預覽
      canDownload: canDownload.value, // 是否可以下載
    },
    expireDate.value, // 到期日
  );
  saving.value = false; // 結束處理

  if (!result.ok) { // 處理失敗的情況
    snackbar.show(result.error.text, result.error.type); // 失敗：保留內容，讓使用者修正
    return; // 結束，不再往下
  }

  snackbar.show("分享完成", "success"); // 顯示成功通知
  groupNumber.value = ""; // 清除群組，方便繼續分享給下一個
  void load(); // 重新載入分享紀錄
}

/** 使用者確認後撤銷分享。 */
async function confirmRevoke(record: ShareRecord): Promise<void> {
  revoking.value = true; // 顯示處理中
  const result = await revokeShare(record.shareId); // 呼叫 service
  revoking.value = false; // 結束處理

  if (!result.ok) { // 處理失敗的情況
    snackbar.show(result.error.text, result.error.type); // 失敗：保留視窗，讓使用者重試或取消
    return; // 結束，不再往下
  }

  snackbar.show("已撤銷分享", "success"); // 顯示成功通知
  revokeTarget.value = null; // 關閉確認視窗
  void load(); // 重新載入分享紀錄
}

/** 把權限與期限組成一段說明。 */
function describe(record: ShareRecord): string {
  const permissions = [record.canPreview && "預覽", record.canDownload && "下載"].filter(Boolean).join("、"); // 只列出允許的項目
  return `可${permissions}，${record.expiresAt ? `${record.expiresAt} 到期` : "不限期"}`; // 例如：可預覽，不限期
}

onMounted(load); // 彈窗出現後立即載入
</script>

<template>
  <!-- 彈窗外框；執行中時不能關閉 -->
  <BaseDialog :title="`分享：${document.name}`" :busy="saving" @close="emit('close')">
    <!-- 建立分享 -->
    <v-form @submit.prevent="submit">
      <!-- 分享對象 -->
      <v-text-field v-model="groupNumber" label="群組編號" :disabled="saving" />
      <!-- 權限 -->
      <div class="d-flex ga-4">
        <!-- 允許預覽 -->
        <v-checkbox v-model="canPreview" label="可預覽" hide-details :disabled="saving" />
        <!-- 允許下載 -->
        <v-checkbox v-model="canDownload" label="可下載" hide-details :disabled="saving" />
      </div>
      <!-- 到期日 -->
      <v-text-field v-model="expireDate" type="date" label="到期日（空白代表不限期）" :disabled="saving" />
      <!-- 送出 -->
      <v-btn type="submit" color="primary" :loading="saving" :disabled="!canSubmit">分享</v-btn>
    </v-form>

    <!-- 分享紀錄：有功能的人才看得到 -->
    <template v-if="canViewHistory">
      <!-- 分隔線 -->
      <v-divider class="my-4" />
      <!-- 區塊標題 -->
      <h3 class="text-subtitle-1">分享紀錄</h3>
      <!-- 情況一：正在載入 -->
      <LoadingIndicator v-if="loading" />
      <!-- 情況二：載入失敗，可以重試 -->
      <template v-else-if="error">
        <!-- 顯示失敗原因 -->
        <AlertMessage :type="error.type" :text="error.text" />
        <!-- 失敗時可以再試一次 -->
        <v-btn color="primary" @click="load">重新載入</v-btn>
      </template>
      <!-- 情況三：沒有分享紀錄 -->
      <p v-else-if="records.length === 0" class="py-4">尚未分享給任何群組</p>
      <!-- 情況四：顯示分享紀錄 -->
      <v-list v-else>
        <!-- 每筆紀錄一列 -->
        <v-list-item
          v-for="record in records"
          :key="record.shareId"
          :title="`${record.groupName}（${record.groupNumber}）`"
          :subtitle="describe(record)"
        >
          <!-- 右側的撤銷按鈕：有功能的人才看得到 -->
          <template v-if="session.can(functionIds.revokeShare)" #append>
            <!-- 按下後先開啟確認視窗 -->
            <v-btn variant="text" color="error" size="small" @click="revokeTarget = record">撤銷</v-btn>
          </template>
        </v-list-item>
      </v-list>
    </template>

    <!-- 撤銷前的確認視窗 -->
    <ConfirmDialog
      v-if="revokeTarget"
      title="撤銷分享"
      :text="`確定要撤銷「${revokeTarget.groupName}」的分享嗎？`"
      confirm-text="撤銷"
      :busy="revoking"
      @close="revokeTarget = null"
      @confirm="confirmRevoke(revokeTarget)"
    />
  </BaseDialog>
</template>
