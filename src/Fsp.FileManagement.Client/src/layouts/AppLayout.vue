<!--
  檔案：src/layouts/AppLayout.vue
  用途：全站的外框，包含上方標題列、選單與通知。會先載入登入身分，再顯示頁面。
  說明：登入身分載入成功後才顯示頁面，因此各頁面可以直接使用權限
  使用：main.ts 啟動後最外層的畫面
  注意：新增選單時修改 routes.ts，不需要修改這裡
-->
<script setup lang="ts">
import { computed, onMounted, ref } from "vue"; // Vue 的基本功能
import { useRoute } from "vue-router"; // 取得目前的頁面
import AlertMessage from "@/components/ui/AlertMessage.vue"; // 錯誤訊息
import LoadingIndicator from "@/components/ui/LoadingIndicator.vue"; // 載入中圖示
import SnackbarAlert from "@/components/ui/SnackbarAlert.vue"; // 短暫通知
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式
import { pageRoutes } from "@/router"; // 所有頁面
import { useSessionStore } from "@/store/session"; // 登入身分與權限

const route = useRoute(); // 目前的頁面
const session = useSessionStore(); // 目前登入的人
const loading = ref(true); // 是否正在載入登入身分
const error = ref<ViewError | null>(null); // 載入失敗的訊息
const menu = computed(() => pageRoutes.filter((page) => session.can(page.meta?.functionId))); // 只列出有權限的頁面
const canViewPage = computed(() => session.can(route.meta.functionId)); // 直接輸入網址時也要檢查權限

/** 載入登入身分；失敗時可以重新執行。 */
async function load(): Promise<void> {
  loading.value = true; // 顯示載入中
  error.value = await session.load(); // 成功時會得到 null
  loading.value = false; // 結束載入
}

onMounted(load); // 畫面出現後立即載入
</script>

<template>
  <!-- Vuetify 規定所有元件都要放在 v-app 裡 -->
  <v-app>
    <!-- 上方標題列 -->
    <v-app-bar color="primary">
      <!-- 系統名稱 -->
      <v-app-bar-title>檔案管理平台</v-app-bar-title>
      <!-- 選單：每個頁面一個按鈕，目前頁面會自動標示 -->
      <v-btn v-for="page in menu" :key="page.path" :to="page.path">{{ page.meta?.title }}</v-btn>
      <!-- 登入的人；載入完成後才顯示 -->
      <span v-if="session.me" class="mx-4">{{ session.me.departmentName }} {{ session.me.userName }}</span>
    </v-app-bar>

    <!-- 頁面內容 -->
    <v-main>
      <!-- fluid 讓內容使用整個畫面寬度；大螢幕最多 1600 像素，避免一行太長 -->
      <v-container fluid style="max-width: 1600px">
        <!-- 情況一：正在載入登入身分 -->
        <LoadingIndicator v-if="loading" />
        <!-- 情況二：載入失敗，可以重試 -->
        <template v-else-if="error">
          <!-- 顯示失敗原因 -->
          <AlertMessage :type="error.type" :text="error.text" />
          <!-- 失敗時可以再試一次 -->
          <v-btn color="primary" @click="load">重新載入</v-btn>
        </template>
        <!-- 情況三：沒有這個頁面的權限 -->
        <AlertMessage v-else-if="!canViewPage" type="error" text="您沒有查看此頁面的權限。" />
        <!-- 情況四：顯示目前網址對應的頁面 -->
        <router-view v-else />
      </v-container>
    </v-main>

    <!-- 全站共用的短暫通知 -->
    <SnackbarAlert />
  </v-app>
</template>
