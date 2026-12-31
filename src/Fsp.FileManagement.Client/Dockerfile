# ============================================================================
# 檔案：Dockerfile
# 用途：把前端打包成 Docker 映像檔，部署時使用，本機開發不會用到。
# 　　　須放在 Fsp.FileManagement 專案的 src 資料夾下，並於專案根目錄執行：
# 　　　　docker build -f src/Fsp.FileManagement.Client/Dockerfile .
# 說明：第一階段建置網頁，第二階段只放網頁成品與 Nginx
# 使用：部署時使用
# 注意：需要 package-lock.json，因此部署前要先執行過 npm install 並提交這個檔案
# ============================================================================

# 第一階段：使用 Node.js 建置網頁。
FROM node:24-alpine AS build
# 之後的指令都在 /app 執行。
WORKDIR /app
# 先只複製套件清單；清單沒有變動時，Docker 可以沿用上次下載的套件。
COPY src/Fsp.FileManagement.Client/package*.json ./
# 依 package-lock.json 安裝完全相同的套件版本。
RUN npm ci
# 複製其餘程式。
COPY src/Fsp.FileManagement.Client/ ./
# 產生 dist 資料夾。
RUN npm run build

# 第二階段：只保留 Nginx 與網頁成品，映像檔比較小。
FROM nginx:alpine
# 套用 Nginx 設定。
COPY src/Fsp.FileManagement.Client/nginx.conf /etc/nginx/conf.d/default.conf
# 從第一階段複製網頁成品。
COPY --from=build /app/dist /usr/share/nginx/html
# 說明容器使用的埠號。
EXPOSE 8080
