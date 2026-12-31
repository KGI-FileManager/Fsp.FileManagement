<!--
  檔案：src/modules/permission/pages/DevIdentityPage.vue
  用途：開發時查看目前權限並切換測試帳號（人員四）。正式環境不會載入。
  說明：切換帳號會連到後端的 /api/dev/login，完成後回到首頁
  使用：開發時測試不同權限
  注意：不可用於正式環境
-->
<script setup lang="ts">
import { useSessionStore } from "@/store/session"; // 登入身分與權限

const session = useSessionStore(); // 目前登入的人

// 測試帳號，須與後端 appsettings.filemanagement.Development.json 的 DevUsers 一致。
const accounts = [
  { userId: "staff01", label: "甲部經辦" }, // 甲部的一般人員
  { userId: "manager01", label: "甲部主管" }, // 甲部主管，可以使用版本管理
  { userId: "staff02", label: "乙部經辦" }, // 用來測試跨部門
  { userId: "manager02", label: "乙部主管" }, // 用來測試跨部門
];
</script>

<template>
  <!-- 頁面標題 -->
  <h1 class="text-h5 mb-4">測試身分</h1>

  <!-- 切換帳號 -->
  <v-card title="切換測試帳號" class="mb-4">
    <!-- 按鈕排列，寬度不足時自動換行 -->
    <v-card-text class="d-flex flex-wrap ga-2">
      <!-- 使用 href 重新載入網頁；後端記住帳號後會自動回到首頁 -->
      <v-btn
        v-for="account in accounts"
        :key="account.userId"
        :href="`/api/dev/login/${account.userId}`"
        :color="account.userId === session.me?.userId ? 'primary' : undefined"
      >
        {{ account.label }}
      </v-btn>
    </v-card-text>
  </v-card>

  <!-- 目前身分的資料，來自 GET /api/me -->
  <v-card v-if="session.me" title="目前身分">
    <!-- 目前登入者的資料 -->
    <v-list>
      <!-- 員工 -->
      <v-list-item title="員工" :subtitle="`${session.me.userName}（${session.me.userId}）`" />
      <!-- 部門 -->
      <v-list-item title="部門" :subtitle="`${session.me.departmentName}（${session.me.departmentId}）`" />
      <!-- 群組：可能有多個，以頓號連接 -->
      <v-list-item
        title="群組"
        :subtitle="session.me.groups.map((group) => `${group.groupName}（${group.groupNumber}）`).join('、')"
      />
      <!-- 功能編號：內容較長，使用一般文字讓它自動換行 -->
      <v-list-item title="可用功能編號">
        <!-- 所有可用的功能編號 -->
        <p class="text-body-2">{{ session.me.functionIds.join("、") }}</p>
      </v-list-item>
    </v-list>
  </v-card>
</template>
