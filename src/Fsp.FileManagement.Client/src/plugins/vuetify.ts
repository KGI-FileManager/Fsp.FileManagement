// ============================================================================
// 檔案：src/plugins/vuetify.ts
// 用途：Vuetify 的元件、圖示與企業配色設定。配色沿用公司規範提供的檔案，不可自行修改顏色。
// 說明：所有 Vuetify 元件都套用相同主題
// 使用：main.ts
// 注意：顏色在畫面中使用 primary、error 等名稱，不要直接寫色碼
// ============================================================================

import { createVuetify } from "vuetify"; // 建立 Vuetify
import * as components from "vuetify/components"; // 所有正式元件
import * as directives from "vuetify/directives"; // 所有指令，例如水波紋效果
import * as labsComponents from "vuetify/labs/components"; // 所有實驗性元件
import { aliases, mdi } from "vuetify/iconsets/mdi"; // Material Design 圖示

const vuetify = createVuetify({ // 套用以下設定
  components: { // 要註冊的元件
    ...components, // 註冊正式元件，畫面可直接使用 v-btn 等標籤
    ...labsComponents, // 註冊實驗性元件
  },
  directives, // 註冊指令
  icons: { // 圖示設定
    defaultSet: "mdi", // 預設使用 mdi 圖示
    aliases, // Vuetify 內建圖示的對應名稱
    sets: { // 可用的圖示集
      mdi, // 載入 mdi 圖示
    },
  },
  theme: { // 主題設定
    defaultTheme: "light", // 預設使用淺色主題
    themes: { // 各主題的內容
      light: { // 淺色主題
        colors: { // 顏色清單；畫面以名稱使用，例如 color="primary"
          background: "#F4F7FB", // 頁面背景
          surface: "#FFFFFF", // 卡片與彈窗背景
          "surface-bright": "#FBFDFF", // 較亮的區塊背景
          "surface-light": "#EDF3FA", // 淺色區塊背景
          "surface-variant": "#D9E4F0", // 次要區塊背景
          "surface-accent": "#E7EEF8", // 強調區塊背景
          "border-subtle": "#D5E0EC", // 淺色邊框
          "border-muted": "#B9C7D8", // 一般邊框
          "text-primary": "#0F172A", // 主要文字
          "text-secondary": "#334155", // 次要文字
          "text-muted": "#475569", // 輔助文字
          "text-disabled": "#9CA3AF", // 停用文字
          "accent-blue": "#1D4ED8", // 藍色強調
          "accent-blue-light": "#60A5FA", // 淺藍色強調
          "accent-red": "#DC2626", // 紅色強調
          "accent-red-light": "#F87171", // 淺紅色強調
          "accent-gold": "#D97706", // 金色強調
          "accent-gold-light": "#FBBF24", // 淺金色強調
          primary: "#00307C", // 企業主色
          "primary-lighten-1": "#007FCC", // 主色變淺 1
          "primary-lighten-2": "#F0F4F7", // 主色變淺 2
          "primary-lighten-3": "#A7C6E7", // 主色變淺 3
          "primary-lighten-4": "#7EB3E4", // 主色變淺 4
          "primary-lighten-5": "#F2F5F8", // 主色變淺 5
          "primary-lighten-6": "#DBEAFE", // 主色變淺 6
          "primary-lighten-7": "#F0F4F7", // 主色變淺 7
          "primary-darken-1": "#005BAC", // 主色變深 1
          "primary-darken-2": "#003B65", // 主色變深 2
          "primary-darken-3": "#041C43", // 主色變深 3
          secondary: "#EB5405", // 企業輔色
          "secondary-lighten-1": "#F28D01", // 輔色變淺 1
          "secondary-lighten-2": "#FEF8F1", // 輔色變淺 2
          "secondary-lighten-3": "#F9E1A3", // 輔色變淺 3
          "secondary-lighten-4": "#F2E8C9", // 輔色變淺 4
          "secondary-darken-1": "#EB6100", // 輔色變深 1
          error: "#B00020", // 錯誤
          info: "#2196F3", // 一般資訊
          neutral: "#747474", // 中性
          success: "#4CAF50", // 成功
          warning: "#FB8C00", // 警告
        },
      },
    },
  },
});

export default vuetify; // 提供給 main.ts 使用
