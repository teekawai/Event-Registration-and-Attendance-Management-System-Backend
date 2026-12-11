# CLAUDE.md – SEvent Backend

Hướng dẫn cho Claude Code (và người mới) khi làm việc trong repo này. Ngắn gọn, chủ yếu trỏ tới tài liệu trong `doc/`. Khi tài liệu và file này lệch nhau, **tài liệu trong `doc/` thắng**; sửa lại file này.

## Dự án
SEvent: hệ thống đăng ký và điểm danh sự kiện (đồ án SSI06, Nhóm 4: Tuấn, Đạo, Hiển, Khải). Repo này là **API**; FE nằm ở repo `Event-Registration-and-Attendance-Management-System-Frontend`.

- Stack: ASP.NET Core Web API **.NET 10**, EF Core, **SQL Server** (EF Core provider SqlServer), xác thực **JWT stateless + refresh token** (BR-03; code hiện cấu hình JWT Bearer), BCrypt, Swagger/OpenAPI.
- Deploy: 1 VPS chạy `docker compose` (`compose.yaml` + `compose.prod.yaml`, Caddy HTTPS), hướng dẫn ở `doc/deploy.md`. Yêu cầu của thầy: cả API và FE đều phải deploy, demo không dùng localhost (NFR-02).
- Mốc: M1 09/12/2026 (đăng nhập trên URL deploy, **đóng băng API contract**), M2 16/12 (feature freeze), M3 23/12 (nộp).

## Đọc gì trước
Mục lục đầy đủ: [`doc/README.md`](doc/README.md).

| Cần biết | Đọc |
|---|---|
| Phạm vi, role, thuật ngữ, NFR, ma trận quyền, danh sách use case | `doc/srs/00-overview.md` |
| Quy tắc nghiệp vụ `BR-xx`, sơ đồ trạng thái, công thức KPI | `doc/srs/01-business-rules.md` |
| Một chức năng cụ thể `FR-xx-nn` | `doc/srs/use-cases/FR-xx-nn-*.md` |
| Danh sách endpoint (method, path, mô tả) | `doc/api-contract.md` |
| Bảng, cột, ràng buộc DB | `doc/database/sevent_schema.sql` |
| Cấu trúc thư mục, quy ước code, git, test, CI | `doc/CONTRIBUTING.md` |
| Mốc thời gian, ai làm use case nào | `doc/plan.md` |

Khi nhận việc theo mã (ví dụ "làm FR-PA-04"), đọc file use case đó + các BR nó trỏ tới + endpoint tương ứng trong `api-contract.md` **trước khi viết code**.

## Lệnh
```bash
dotnet restore
dotnet build
dotnet run --project Event-Registration-and-Attendance-Management-System-Backend     # Swagger ở /swagger
dotnet test                                                                         # khi đã có SEvent.Tests
dotnet ef migrations add <TenMigration> --project Event-Registration-and-Attendance-Management-System-Backend
dotnet ef database update --project Event-Registration-and-Attendance-Management-System-Backend
dotnet run --project Event-Registration-and-Attendance-Management-System-Backend -- --seed  # seed demo NFR-08 vào DB trống, cần Seed:DemoPassword
```
Secret local dùng `dotnet user-secrets` (`ConnectionStrings:Default`, `Jwt:Key`, `Seed:DemoPassword` khi seed), xem CONTRIBUTING mục 2.

## Kiến trúc (tóm tắt CONTRIBUTING mục 3–7)
- Quy tắc **cứng** (CONTRIBUTING 0.1) không có ngoại lệ; còn lại là **mặc định**, được lệch nếu ghi lý do trong PR (`Lệch quy ước: ... vì ...`). Quyết định theo mức ảnh hưởng (CONTRIBUTING 0.2): trong module mình thì tự quyết; phần dùng chung (`Program.cs`, `Models/`, `Common/`, `Middleware/`, cấu trúc thư mục, package, mẫu kiến trúc, project mới, CI) cần 1 người bị ảnh hưởng approve, không cần cả nhóm.
- 1 project Web API, chia lớp: `Controllers/` (mỏng, không có logic) → `Services/` (logic BR) → `Repositories/` (truy vấn DB) → `Models/AppDbContext` (EF Core). `Middleware/` chứa middleware dùng chung. Đổi mẫu cho cả project là thay đổi dùng chung, PR riêng.
- `Entities/` ánh xạ bảng; `Dtos/` theo trường dữ liệu trong use case; không trả entity ra controller.
- Lỗi: ném `AppException` với mã trong `Common/Errors/ErrorCodes`; middleware trong `Middleware/` chuyển thành ProblemDetails (`code`, `errors`, `traceId`) (format ở `api-contract.md` mục 1.4).
- Phân trang/sắp xếp/tìm kiếm theo NFR-07 (`page`, `pageSize` ≤ 100, `sort=-field`, `q`).
- Quyền 2 lớp (BR-04): `[Authorize(Roles=…)]` + kiểm tra sở hữu trong service. Sai sở hữu → `403`, không tồn tại → `404`.
- Enum lưu dạng chuỗi; thời gian là UTC (`DateTimeOffset`) lấy qua `TimeProvider`, không dùng `DateTime.Now`.
- Thao tác đổi trạng thái + ghi lịch sử (BR-14, BR-27), đăng ký có khóa hàng (BR-22), nhập XML (BR-52) đều chạy trong **1 transaction**.

## Quy tắc khi sửa code
**Làm:**
- Ghi mã BR ở chỗ cài đặt (`// BR-23: ...`) và trong commit (`feat(registration): ... (BR-23)`).
- Viết test cho BR phức tạp (danh sách ở CONTRIBUTING mục 8), tên `Method_Condition_ExpectedResult`. Dùng tiêu chí chấp nhận trong file use case làm test case.
- Đổi API → sửa `doc/api-contract.md` **trong cùng PR**. Đổi DB → sửa `doc/database/sevent_schema.sql` + thêm migration mới.
- Commit theo Conventional Commits, branch `<loại>/<số-issue>-<mô-tả>`, PR nhỏ (< ~400 dòng, lớn hơn thì ghi lý do), điều kiện merge theo CONTRIBUTING 9.3. Quy trình branch/commit/PR/CI: CONTRIBUTING mục 9 và skill `contribute`; chạy lệnh của CI ở local trước khi push.

**Không làm:**
- Không thêm chức năng nằm trong mục "KHÔNG làm" của `00-overview.md` (ví dụ đổi mật khẩu, khóa tài khoản, check-out, thu hồi chứng nhận, gửi email, job nền).
- Không tự đoán quy tắc nghiệp vụ. Tài liệu thiếu hoặc mâu thuẫn → hỏi người dùng, đề xuất sửa tài liệu.
- Không đổi/bỏ trường hay mã lỗi của contract sau M1; chỉ được thêm.
- Không sửa migration đã push; tạo migration mới.
- Không commit secret (chuỗi kết nối, `Jwt:Key`). Không đọc/in giá trị trong user-secrets hay biến môi trường trên server deploy.
- Không cho phép DTD/external entity khi đọc XML (BR-56).
- Không push thẳng lên `main`, không `git push --force`.

## Ngôn ngữ
Người dùng viết tiếng Việt; trả lời bằng tiếng Việt. Tên code (class, biến, endpoint) bằng tiếng Anh theo cột "Code" trong bảng thuật ngữ (`00-overview.md` mục 4). Thông báo lỗi trả cho người dùng (`title`, `detail`) bằng tiếng Việt.
