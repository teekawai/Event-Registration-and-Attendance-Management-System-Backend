# CLAUDE.md – SEvent Backend

Hướng dẫn cho Claude Code (và người mới) khi làm việc trong repo này. Ngắn gọn, chủ yếu trỏ tới tài liệu trong `doc/`. Khi tài liệu và file này lệch nhau, **tài liệu trong `doc/` thắng**; sửa lại file này.

## Dự án
SEvent: hệ thống đăng ký và điểm danh sự kiện (đồ án SSI06, Nhóm 4: Tuấn, Đạo, Hiển, Khải). Repo này là **API**; FE nằm ở repo `Event-Registration-and-Attendance-Management-System-Frontend`.

- Stack: ASP.NET Core Web API **.NET 10**, EF Core, **SQL Server** (EF Core provider SqlServer), xác thực **JWT stateless + refresh token** (BR-03; code hiện cấu hình JWT Bearer), BCrypt, Swagger/OpenAPI.
- Deploy: **nền tảng chưa chốt**. Yêu cầu của thầy: cả API và FE đều phải deploy, demo không dùng localhost (NFR-02).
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
| Cấu trúc thư mục, quy ước code, git, test, AI-Usage | `doc/CONTRIBUTING.md` |

Khi nhận việc theo mã (ví dụ "làm FR-PA-04"), đọc file use case đó + các BR nó trỏ tới + endpoint tương ứng trong `api-contract.md` **trước khi viết code**.

## Lệnh
```bash
dotnet restore
dotnet build
dotnet run --project Event-Registration-and-Attendance-Management-System-Backend     # Swagger ở /swagger
dotnet test                                                                         # khi đã có SEvent.Tests
dotnet ef migrations add <TenMigration> --project Event-Registration-and-Attendance-Management-System-Backend
dotnet ef database update --project Event-Registration-and-Attendance-Management-System-Backend
```
Secret local dùng `dotnet user-secrets` (`ConnectionStrings:Default`, `Jwt:Key`), xem CONTRIBUTING mục 2.

## Kiến trúc (tóm tắt CONTRIBUTING mục 3–7)
- 1 project Web API, chia lớp: `Controllers/` (mỏng, không có logic) → `Services/` (logic BR) → `Data/AppDbContext` (EF Core). **Không** thêm lớp Repository, **không** tạo project mới khi nhóm chưa thống nhất.
- `Entities/` ánh xạ bảng; `Dtos/` theo trường dữ liệu trong use case; không trả entity ra controller.
- Lỗi: ném `AppException` với mã trong `Common/Errors/ErrorCodes`; middleware chuyển thành ProblemDetails (`code`, `errors`, `traceId`) (format chi tiết nhóm sẽ chốt sau).
- Phân trang/sắp xếp/tìm kiếm theo NFR-07 (`page`, `pageSize` ≤ 100, `sort=-field`, `q`).
- Quyền 2 lớp (BR-04): `[Authorize(Roles=…)]` + kiểm tra sở hữu trong service. Sai sở hữu → `403`, không tồn tại → `404`.
- Enum lưu dạng chuỗi; thời gian là UTC (`DateTimeOffset`) lấy qua `TimeProvider`, không dùng `DateTime.Now`.
- Thao tác đổi trạng thái + ghi lịch sử (BR-14, BR-27), đăng ký có khóa hàng (BR-22), nhập XML (BR-52) đều chạy trong **1 transaction**.

## Quy tắc khi sửa code
**Làm:**
- Ghi mã BR ở chỗ cài đặt (`// BR-23: ...`) và trong commit (`feat(registration): ... (BR-23)`).
- Viết test cho BR phức tạp (danh sách ở CONTRIBUTING mục 8), tên `Method_Condition_ExpectedResult`. Dùng tiêu chí chấp nhận trong file use case làm test case.
- Đổi API → sửa `doc/api-contract.md` **trong cùng PR**. Đổi DB → sửa `doc/database/sevent_schema.sql` + thêm migration mới.
- Commit theo Conventional Commits, branch `<loại>/<số-issue>-<mô-tả>`, PR nhỏ (< ~400 dòng). Quy trình branch/commit/PR/CI: CONTRIBUTING mục 9 và skill `contribute`; chạy lệnh của CI ở local trước khi push.

**Không làm:**
- Không thêm chức năng nằm trong mục "KHÔNG làm" của `00-overview.md` (ví dụ đổi mật khẩu, khóa tài khoản, check-out, thu hồi chứng nhận, gửi email, job nền).
- Không tự đoán quy tắc nghiệp vụ. Tài liệu thiếu hoặc mâu thuẫn → hỏi người dùng, đề xuất sửa tài liệu.
- Không đổi/bỏ trường hay mã lỗi của contract sau M1; chỉ được thêm.
- Không sửa migration đã push; tạo migration mới.
- Không commit secret (chuỗi kết nối, `Jwt:Key`). Không đọc/in giá trị trong user-secrets hay biến môi trường trên server deploy.
- Không cho phép DTD/external entity khi đọc XML (BR-56).
- Không push thẳng lên `main`, không `git push --force`.

## Ghi nhận sử dụng AI (bắt buộc, thầy chấm điểm)
Theo CONTRIBUTING mục 10. Sau mỗi việc có dùng Claude cho repo này, nhắc người dùng (hoặc tự thêm nếu được yêu cầu):
- 1 dòng trong `AI-Usage/register.md`: mã `AI-0xx`, ngày, người, công cụ, mục đích, quyết định (Chấp nhận / Sửa / Từ chối / Chỉ để học), commit liên quan.
- Prompt + tóm tắt kết quả trong `AI-Usage/prompts/AI-0xx.md`.
- Commit có code do AI gợi ý thêm dòng `AI: AI-0xx` ở cuối message.
- Khi đề xuất của AI bị sửa hoặc từ chối, ghi lại lý do (nhóm cần ≥ 3 trường hợp).

## Ngôn ngữ
Người dùng viết tiếng Việt; trả lời bằng tiếng Việt. Tên code (class, biến, endpoint) bằng tiếng Anh theo cột "Code" trong bảng thuật ngữ (`00-overview.md` mục 4). Thông báo lỗi trả cho người dùng (`title`, `detail`) bằng tiếng Việt.

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

Rules:
- When graphify-out/graph.json exists, use the graph before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. For a precise structural lookup, run a terse `file:line` command — `graphify def NAME`, `graphify callers NAME` / `graphify callees NAME` (add `--depth 3` for callers of callers), `graphify chain FROM TO`, `graphify importers FILE`, `graphify tests NAME`, or `graphify outline FILE`; `callers` already cross-checks with rg, so do not grep again to confirm. Use `graphify query "<question>"` for a broad question about how a feature spans files. Read raw files only for the lines these commands point to. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.
