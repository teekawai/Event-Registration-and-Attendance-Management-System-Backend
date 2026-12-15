# SEvent Backend

API của hệ thống đăng ký và điểm danh sự kiện SEvent (ASP.NET Core .NET 10, EF Core, SQL Server). Tài liệu: [`doc/README.md`](doc/README.md), quy trình đóng góp: [`doc/CONTRIBUTING.md`](doc/CONTRIBUTING.md).

## Chạy bằng Docker (SQL Server + migration + API)

```bash
cp .env.example .env      # đổi MSSQL_SA_PASSWORD và JWT_KEY; .env không được commit
docker compose up --build
```

- API: http://localhost:8080, Swagger UI: http://localhost:8080/swagger, OpenAPI: http://localhost:8080/openapi/v1.json.
- Service `migrate` chạy EF Core migration bundle rồi thoát; `api` chỉ khởi động sau khi migration xong.
- Dữ liệu DB nằm trong volume `sevent-db`; xóa sạch: `docker compose down -v`.

## Chạy bằng dotnet (SQL Server có sẵn)

```bash
dotnet user-secrets set "ConnectionStrings:Default" "<chuỗi kết nối>" --project Event-Registration-and-Attendance-Management-System-Backend
dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên ≥ 32 ký tự>" --project Event-Registration-and-Attendance-Management-System-Backend
dotnet tool restore
dotnet ef database update --project Event-Registration-and-Attendance-Management-System-Backend
dotnet run --project Event-Registration-and-Attendance-Management-System-Backend
```

Muốn chỉ chạy SQL Server trong Docker: `docker compose up db` (cổng `DB_PORT`, mặc định 1433).

## Deploy

VPS chạy `docker compose -f compose.yaml -f compose.prod.yaml` (thêm FE, Caddy HTTPS, login DB riêng cho API): [`doc/deploy.md`](doc/deploy.md).
