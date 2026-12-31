// ============================================================================
// 檔案：src/store/session.ts
// 用途：存放目前登入的人與可用功能（人員四負責）。
// 　　　這是前端唯一的權限來源，以後更換權限系統時只需要修改這個檔案。
// 說明：從 GET /api/me 取得資料，並提供 can(功能編號) 判斷
// 使用：AppLayout、路由與所有需要判斷權限的畫面
// 注意：一律使用功能編號，不可判斷「是不是主管」
// ============================================================================

import { defineStore } from "pinia"; // 建立共用狀態
import { computed, ref } from "vue"; // 建立會自動更新畫面的變數
import { getData } from "@/api/client"; // 呼叫 API
import { toResult } from "@/api/toResult"; // 統一處理成功與失敗
import type { ViewError } from "@/constants/alertMessages"; // 畫面使用的錯誤格式

/** 使用者所屬的群組。 */
export interface UserGroup {
  groupNumber: string; // 群組編號
  groupName: string; // 群組名稱
  departmentId: string; // 群組所屬部門
}

/** 目前登入的人，須與後端 MeResponse.cs 一致。 */
export interface Me {
  userId: string; // 員工代號
  userName: string; // 員工姓名
  departmentId: string; // 部門代號
  departmentName: string; // 部門名稱
  groups: UserGroup[]; // 所屬群組
  functionIds: number[]; // 可以使用的功能編號
}

export const useSessionStore = defineStore("session", () => { // 建立名為 session 的共用狀態
  const me = ref<Me | null>(null); // 尚未載入時為 null
  const allowedIds = computed(() => new Set(me.value?.functionIds ?? [])); // 轉成 Set，查詢編號比較快

  /** 載入登入身分；成功時回傳 null，失敗時回傳錯誤訊息。 */
  async function load(): Promise<ViewError | null> {
    const result = await toResult(() => getData<Me>("/me")); // 呼叫 GET /api/me
    if (!result.ok) return result.error; // 失敗時交給畫面顯示
    me.value = result.data; // 記住登入的人
    return null; // 沒有錯誤
  }

  /** 是否可以使用某個功能；只控制畫面顯示，真正的權限由後端檢查。 */
  function can(functionId?: number): boolean {
    return functionId === undefined || allowedIds.value.has(functionId); // 沒有設定編號代表不限制
  }

  return { me, load, can }; // 提供給其他檔案使用
});
