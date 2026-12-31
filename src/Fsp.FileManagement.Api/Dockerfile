# ============================================================================
# 檔案：Dockerfile
# 用途：把後端包裝成 Docker 映像檔
# 說明：分成兩個階段：第一階段用 SDK 編譯，第二階段只放執行需要的檔案，因此映像檔較小
# 注意：在專案根目錄執行 docker build -f src/Fsp.FileManagement.Api/Dockerfile .；不使用 Docker 時可以忽略
# ============================================================================

# 第一階段：使用 .NET 8 SDK 編譯
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# 之後的指令都在 /app 執行
WORKDIR /app
# 複製專案檔案；.dockerignore 列出的項目不會複製
COPY . .
# 編譯並輸出到 /publish
RUN dotnet publish src/Fsp.FileManagement.Api -c Release -o /publish

# 第二階段：使用只能執行、不能編譯的環境
FROM mcr.microsoft.com/dotnet/aspnet:8.0
# 之後的指令都在 /app 執行
WORKDIR /app
# 使用台北時間
ENV TZ=Asia/Taipei
# 只取得第一階段編譯好的檔案
COPY --from=build /publish .
# 對外的連接埠
EXPOSE 8080
# 使用一般帳號執行，不使用最高權限
USER $APP_UID
# 容器啟動時執行後端
ENTRYPOINT ["dotnet", "Fsp.FileManagement.Api.dll"]
