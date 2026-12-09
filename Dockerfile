# syntax=docker/dockerfile:1
# Image API và image chạy migration cho SEvent Backend.
#   docker build --target runtime  -t sevent-api .
#   docker build --target migrator -t sevent-migrator .

ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src
# Khóa giả chỉ để Program.cs khởi động được lúc dotnet-ef đọc model; không phải secret, không có trong image runtime
ENV Jwt__Key=build-only-placeholder-key-not-a-secret-000 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1

COPY dotnet-tools.json Directory.Build.props .editorconfig ./
COPY Event-Registration-and-Attendance-Management-System-Backend/*.csproj Event-Registration-and-Attendance-Management-System-Backend/
RUN dotnet tool restore \
    && dotnet restore Event-Registration-and-Attendance-Management-System-Backend

COPY Event-Registration-and-Attendance-Management-System-Backend/ Event-Registration-and-Attendance-Management-System-Backend/
RUN dotnet publish Event-Registration-and-Attendance-Management-System-Backend -c Release -o /app/publish --no-restore /p:UseAppHost=false
# Migration bundle: 1 file chạy được, không cần SDK trên máy chạy migration
RUN dotnet ef migrations bundle --project Event-Registration-and-Attendance-Management-System-Backend \
    --configuration Release --self-contained -r linux-x64 -o /app/efbundle

FROM mcr.microsoft.com/dotnet/runtime-deps:${DOTNET_VERSION} AS migrator
WORKDIR /app
COPY --from=build /app/efbundle ./efbundle
USER $APP_UID
# Chuỗi kết nối lấy từ biến môi trường ConnectionStrings__Default
ENTRYPOINT ["./efbundle"]

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Event-Registration-and-Attendance-Management-System-Backend.dll"]
