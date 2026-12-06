# SEvent Backend – Quy ước làm việc

> Áp dụng cho cả 4 thành viên. Phiên bản 1.0, ngày 05/12/2026.
> Mục đích: code của 4 người trông như 1 người viết, PR dễ review, và lịch sử repo đủ làm bằng chứng đóng góp cho thầy.

Tài liệu nghiệp vụ: [`srs/00-overview.md`](srs/00-overview.md) (mục lục: [`README.md`](README.md)). Danh sách endpoint: [`api-contract.md`](api-contract.md).

---

## 1. Công cụ
- .NET SDK 10, IDE tùy chọn (Visual Studio 2026 / Rider / VS Code).
- SQL Server chạy local (container Docker hoặc SQL Server Express) hoặc DB dev riêng trên cloud. **Không** dùng DB production để dev.
- `dotnet-ef` CLI: `dotnet tool install --global dotnet-ef`.
- Git, tài khoản GitHub đã được thêm vào repo.

## 2. Cấu hình và bí mật
- Không commit secret (chuỗi kết nối, `Jwt:Key`, mật khẩu). `appsettings.json` chỉ chứa giá trị không bí mật.
- Local dùng **user-secrets**:
  ```bash
  dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=sevent;User Id=<user>;Password=...;TrustServerCertificate=True"
  dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên tối thiểu 32 ký tự>"
  ```
- Trên server deploy (nền tảng chưa chốt) dùng biến môi trường: `ConnectionStrings__Default`, `Jwt__Key`, `Cors__AllowedOrigins__0`.
- Lỡ commit secret: báo ngay trong nhóm, đổi secret đó, rồi mới xóa khỏi code.

## 3. Cấu trúc thư mục
Một project Web API, chia theo lớp. Không tạo thêm project (class library) nếu nhóm chưa thống nhất.

```
Event-Registration-and-Attendance-Management-System-Backend/
├── Controllers/        # Chỉ nhận request, gọi service, trả response. Không chứa logic nghiệp vụ.
├── Services/           # Logic nghiệp vụ (BR-xx). Mỗi nhóm chức năng 1 cặp IXxxService + XxxService.
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/ # IEntityTypeConfiguration<T> cho từng entity (khóa, index, check).
│   ├── Migrations/     # Do dotnet-ef sinh ra, không sửa tay trừ khi thật cần.
│   └── Seed/           # Seed data (NFR-08).
├── Entities/           # Lớp ánh xạ bảng: User, Event, Session, Registration, ...
├── Dtos/               # Request/Response theo use case và api-contract.md, chia thư mục con theo nhóm (Events/, Registrations/...).
├── Common/
│   ├── Errors/         # AppException, ErrorCodes, middleware xử lý lỗi.
│   ├── Paging/         # PagedRequest, PagedResult<T>.
│   └── Auth/           # Hằng số role, helper lấy user hiện tại, kiểm tra sở hữu.
├── Xml/                # Xsd, import/export XML.
├── Reports/            # Truy vấn tổng hợp.
└── Program.cs
doc/                    # README.md, srs/, api-contract.md, CONTRIBUTING.md, database/, xml/ ...
AI-Usage/               # Bằng chứng sử dụng AI (mục 10).
```
Không truy cập `AppDbContext` trực tiếp từ controller. Không dùng thêm lớp Repository: service dùng `AppDbContext` trực tiếp (EF Core đã là repository + unit of work).

## 4. Quy ước code C#
- Theo quy ước chuẩn của .NET: `PascalCase` cho class, method, property; `camelCase` cho biến cục bộ, tham số; `_camelCase` cho field private; interface bắt đầu bằng `I`.
- Mỗi file 1 class public, tên file trùng tên class.
- Bật `Nullable`; không dùng `!` để tắt cảnh báo nếu chưa chắc giá trị khác null.
- Mọi method truy cập DB là `async` và nhận `CancellationToken ct`; tên kết thúc bằng `Async`.
- Đọc dữ liệu thì dùng `AsNoTracking()` và `Select` thẳng ra DTO; không trả entity ra ngoài controller.
- Hằng số role, trạng thái dùng `enum` C# lưu dạng chuỗi (`HasConversion<string>()`), không viết chuỗi rời rạc `"Confirmed"` trong code.
- Thời gian: luôn `DateTimeOffset.UtcNow` / kiểu `DateTimeOffset` (hoặc `DateTime` Kind=Utc); không dùng `DateTime.Now`. Lấy thời gian qua `TimeProvider` inject để test được BR liên quan thời gian.
- Comment bằng tiếng Việt hoặc tiếng Anh đều được, nhưng chỉ viết khi giải thích **tại sao**. Chỗ cài đặt một BR thì ghi mã: `// BR-23: tự động đẩy danh sách chờ`.
- Namespace gốc là `SEvent` (`SEvent.Services`, `SEvent.Controllers`…), dùng file-scoped namespace.
- Lint: quy tắc trong `.editorconfig` + .NET analyzer (`Directory.Build.props`, `AnalysisLevel=latest-recommended`). CI build với `-warnaserror` nên mọi cảnh báo đều làm đỏ CI. Tắt rule phải ghi lý do trong `.editorconfig`.
- Chạy `dotnet format` trước khi commit.

## 5. Database và EF Core
- Tên bảng, cột trong DB là `snake_case` (dùng package `EFCore.NamingConventions`, `UseSnakeCaseNamingConvention()`); trong C# vẫn là PascalCase.
- Thiết kế gốc: `doc/database/sevent_schema.sql`. Entity và migration phải khớp file này. Đổi thiết kế thì sửa file SQL + ERD trong **cùng PR** với migration.
- Mỗi PR tối đa 1 migration, tên rõ nghĩa: `dotnet ef migrations add AddFeedbacksTable`.
- Không sửa migration đã merge vào `main`. Cần sửa thì tạo migration mới.
- Trước khi tạo migration: pull `main` mới nhất để tránh 2 migration song song. Trùng thì người merge sau xóa migration của mình và tạo lại.
- Thao tác ghi nhiều bảng (đổi trạng thái + lịch sử, đăng ký + đẩy waitlist, nhập XML) phải nằm trong 1 transaction (`BeginTransactionAsync`).

## 6. API
- Theo đúng `api-contract.md` (method, đường dẫn) và dữ liệu/lỗi ghi trong use case. Thấy contract chưa hợp lý thì sửa contract trong PR và báo FE, **không** tự trả khác đi.
- Route: danh từ số nhiều, chữ thường, gạch ngang: `/api/events/{id}/status-history`. Hành động không phải CRUD dùng `POST /.../{hành-động}`: `/cancel`, `/check-in`, `/finalize`, `/issue`.
- Controller kế thừa `ControllerBase`, có `[ApiController]`, `[Route("api/...")]`, khai báo `[Authorize(Roles = ...)]` ở từng action theo cột "Quyền" của contract. Endpoint Public ghi rõ `[AllowAnonymous]`.
- Kiểm tra sở hữu (Organiser/Staff/Speaker/Participant) đặt trong **service**, không chỉ dựa vào `[Authorize]`.
- Mỗi action có `[ProducesResponseType]` cho các mã thành công và lỗi chính để Swagger hiển thị đúng.

## 7. Validation và xử lý lỗi
- Validate request bằng DataAnnotations trên DTO (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]`…) cho lỗi định dạng; quy tắc cần đọc DB (trùng tên, sức chứa, trạng thái) kiểm tra trong service.
- Lỗi nghiệp vụ: `throw new AppException(ErrorCodes.RegistrationClosed, "Đã quá hạn đăng ký.")`. Middleware chung đổi exception thành ProblemDetails đúng format trong contract mục 1.4. Không `try/catch` để trả lỗi trong controller.
- Thông báo lỗi trả ra ngoài viết tiếng Việt, rõ ràng, không lộ chi tiết kỹ thuật (tên bảng, câu SQL, stack trace).
- Lỗi vi phạm unique/foreign key của DB (`DbUpdateException`) được middleware đổi thành `409 CONFLICT`, làm lưới an toàn; service vẫn phải kiểm tra trước.

## 8. Test
- Project test: `SEvent.Tests` (xUnit). Integration test dùng `SEvent.Tests/Infrastructure/SEventApiFactory` (WebApplicationFactory).
- Mỗi BR có logic phức tạp phải có test: BR-22, BR-23, BR-24, BR-28, BR-29, BR-33, BR-34, BR-52…BR-55. Tên test: `Method_Condition_ExpectedResult`, ví dụ `Register_SessionFull_ReturnsWaitlisted`.
- Test quy tắc biên (`srs/00-overview.md` mục 8) là bắt buộc và ghi vào AI-Usage.
- Coverage: `dotnet test --settings coverage.runsettings --results-directory TestResults` (coverlet), báo cáo bằng `dotnet tool restore && dotnet reportgenerator ...` (lệnh đầy đủ trong skill `contribute`, `references/backend.md`). CI đăng bảng coverage lên job summary. Chưa có ngưỡng tối thiểu; PR thêm logic thì coverage không được giảm.
- Postman collection lưu ở `doc/postman/`, mỗi endpoint có ít nhất 1 request thành công và 1 request lỗi.

## 9. Git: branch, commit, PR, CI

Team Frontend dùng cùng quy ước branch/commit/PR (repo Frontend có `docs/CONTRIBUTING.md` và skill riêng). Claude Code đọc quy trình của repo này qua skill `.claude/skills/contribute/` (gõ `/contribute`).

### 9.1 Branch
- `main` luôn chạy được và tự deploy. Không push thẳng lên `main` (repo không bật branch protection, mọi người tự tuân thủ).
- Mỗi issue 1 branch, tách từ `main` mới nhất: `<loại>/<số-issue>-<mô-tả-ngắn>`
  - `feat/12-registration-waitlist`, `fix/30-checkin-timezone`, `docs/5-api-contract`, `chore/8-ci-deploy`.
- Xóa branch sau khi merge.

### 9.2 Commit
Theo [Conventional Commits](https://www.conventionalcommits.org/), viết **tiếng Anh**, ngắn gọn, ở thể mệnh lệnh (tiêu đề PR cũng tiếng Anh vì Squash merge biến nó thành commit; mô tả PR viết tiếng Việt):
```
<loại>(<phạm vi>): <mô tả>

[nội dung chi tiết, tùy chọn]

Refs #12
```
- `loại`: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`, `ci`.
- `phạm vi`: `auth`, `event`, `session`, `registration`, `attendance`, `feedback`, `certificate`, `xml`, `report`, `db`, `seed` (FE thêm `ui`, `layout`, `api`). Bỏ phạm vi được khi thay đổi toàn repo (`ci: ...`).
- Ví dụ: `feat(registration): auto-promote waitlist on cancellation (BR-23)`.
- Commit nhỏ, mỗi commit 1 ý. Code do AI gợi ý thì thêm dòng `AI: AI-0xx` ở cuối commit (mục 10).
- Mỗi người commit bằng tài khoản GitHub của chính mình (`git config user.email` trùng email GitHub), để thầy thấy đóng góp.

### 9.3 Pull Request
- Tiêu đề PR theo format commit, ≤ 72 ký tự (CI kiểm tra). Mô tả (tiếng Việt) theo template `.github/pull_request_template.md`: tóm tắt + `Closes #12`, thay đổi chính, FR/BR và PR liên quan, cách kiểm tra (ảnh Swagger/Postman), checklist.
- Điều kiện merge:
  1. Build và test trên CI xanh.
  2. Có **ít nhất 1 approve** của người review theo [bản kế hoạch và phân công](https://claude.ai/artifact/EWdcJk1GE3wQmVUKbJ2U58).
  3. Đã cập nhật tài liệu nếu đổi contract/DB.
- Người review phải để lại **ít nhất 1 nhận xét cụ thể** (không chỉ "LGTM"), vì thầy chấm bằng chứng peer review. Review trong 24 giờ.
- PR nhỏ: dưới khoảng 400 dòng thay đổi (không tính migration). Lớn hơn thì tách.
- Merge bằng **Squash and merge**.

### 9.4 Issue
- Mỗi việc là 1 issue, có người được assign, nhãn (`backend`, `frontend`, `docs`, `bug`, `feedback`) và milestone (M1 09/12, M2 16/12, M3 23/12).
- Góp ý cho nhau hằng tuần bằng issue nhãn `feedback`.

### 9.5 CI (GitHub Actions)
| Workflow | Check | Nội dung |
|---|---|---|
| `.github/workflows/ci.yml` | `build` | `dotnet restore` → `dotnet format --verify-no-changes` → `dotnet build -c Release -warnaserror` → `dotnet test` + coverage |
| `.github/workflows/pr-checks.yml` | `pr-lint` | Tiêu đề PR theo Conventional Commits; tên branch `<loại>/<số-issue>-<mô-tả>` |

- Chạy đúng các lệnh trên ở local trước khi push. CI đỏ thì không xin review.
- Claude Code: `/create-pr` để chuẩn bị và mở PR, `/review-pr <số>` để review PR.
- Không tắt/bỏ qua bước CI để PR xanh. Sửa workflow bằng PR loại `ci`. `pr-checks.yml` dùng chung với repo Frontend: sửa thì sửa cả 2 bản cho giống nhau.
- Repo không bật branch protection: GitHub không tự chặn merge khi CI đỏ, nên người merge phải tự kiểm tra `build` + `pr-lint` xanh và đã có approve.

## 10. Ghi nhận sử dụng AI
Thầy bắt buộc và chấm 1 điểm cho phần này.
- Mỗi lần dùng AI cho việc liên quan đến repo: thêm 1 dòng vào `AI-Usage/register.md` với mã `AI-0xx`, ngày, người, công cụ, mục đích, quyết định (Chấp nhận / Sửa / Từ chối / Chỉ để học), commit liên quan.
- Lưu nguyên prompt và tóm tắt kết quả vào `AI-Usage/prompts/AI-0xx.md`.
- Code từ AI phải được đọc hiểu, chạy thử, có test trước khi commit; người commit chịu trách nhiệm giải thích được khi bảo vệ.
- Không đưa mật khẩu, khóa API, chuỗi kết nối, dữ liệu cá nhân thật cho AI.
- Mỗi người tự ghi lại ít nhất 1 trường hợp AI đề xuất sai hoặc bị nhóm sửa/từ chối (cả nhóm cần ≥ 3).

## 11. Definition of Done
Một issue chỉ được đóng khi:
- [ ] Code theo quy ước trên, `dotnet build` không cảnh báo mới.
- [ ] Đúng contract; Swagger hiển thị đủ.
- [ ] Có test cho BR liên quan, CI xanh.
- [ ] Có ít nhất 1 request mẫu trong Postman collection.
- [ ] PR đã được review và merge; đã deploy và thử trên môi trường deploy.
- [ ] Ghi AI-Usage nếu có dùng AI.
