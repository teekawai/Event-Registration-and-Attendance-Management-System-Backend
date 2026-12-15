# SEvent Backend – Quy ước làm việc

> Áp dụng cho cả 4 thành viên. Phiên bản 2.0, ngày 07/12/2026.
> Mục đích: code đủ thống nhất để đọc và review dễ, không ai bị kẹt chờ người khác, và lịch sử repo đủ làm bằng chứng đóng góp cho thầy.

Tài liệu nghiệp vụ: [`srs/00-overview.md`](srs/00-overview.md) (mục lục: [`README.md`](README.md)). Danh sách endpoint: [`api-contract.md`](api-contract.md). Phân công và người phụ trách: [`plan.md`](plan.md).

---

## 0. Nguyên tắc chung

Quy ước trong file này có 2 loại:

- **Quy tắc cứng** (mục 0.1): không có ngoại lệ, vì liên quan đến bảo mật, dữ liệu, contract với FE hoặc điểm của cả nhóm.
- **Quy ước mặc định** (mọi thứ còn lại): làm theo khi không có lý do khác. Thấy cách khác hợp hơn cho trường hợp cụ thể thì cứ làm, chỉ cần ghi 1 dòng trong mô tả PR: `Lệch quy ước: <quy ước> vì <lý do>`. Người review chỉ chặn khi cách mới gây hại thật (sai nghiệp vụ, khó bảo trì cho người khác), không chặn vì "khác quy ước".

Khi một cách làm mới được dùng lại ở nhiều chỗ, cập nhật file này qua PR để người sau theo (mục 0.2).

### 0.1 Quy tắc cứng
1. Không commit secret (chuỗi kết nối, `Jwt:Key`, mật khẩu). Lỡ commit thì báo nhóm, đổi secret, rồi mới xóa khỏi code.
2. Không push thẳng lên `main`, không `git push --force` lên branch đã có người khác dùng hoặc đã mở PR.
3. Không sửa migration đã merge vào `main`; cần sửa thì tạo migration mới.
4. Sau M1 (09/12): contract API chỉ được **thêm**, không đổi tên/bỏ trường hay mã lỗi.
5. CI (`build`, `pr-lint`) xanh mới merge. Không tắt bước CI để cho xanh.
6. Mỗi người commit bằng tài khoản GitHub của mình.
7. Có test cho các BR bắt buộc (mục 8) và quy tắc biên.
8. Không làm chức năng nằm trong mục "KHÔNG làm" của `srs/00-overview.md`; không tự đặt quy tắc nghiệp vụ khi tài liệu thiếu (hỏi người phụ trách use case, đề xuất sửa tài liệu).
9. Đọc XML không cho phép DTD/external entity (BR-56).

### 0.2 Ai quyết định
Quyết định theo **mức ảnh hưởng**, không cần cả nhóm đồng ý.

| Mức | Ví dụ | Ai quyết | Cách làm |
|---|---|---|---|
| **Trong vùng của mình** | Cách tổ chức code trong module mình phụ trách (theo `plan.md`), tên biến, tách hàm/class, thêm helper riêng của module | Người làm | Làm luôn. Lệch quy ước mặc định thì ghi 1 dòng trong PR. |
| **Dùng chung** | `Program.cs`, `AppDbContext`/`Models/`, `Common/`, `Middleware/`, cấu trúc thư mục, thêm package, đổi mẫu kiến trúc (ví dụ bỏ lớp Repository), thêm project mới, CI | Người đề xuất + **1 người bị ảnh hưởng** đồng ý | Mở PR (hoặc issue nếu cần bàn trước), ghi lý do. 1 approve của người bị ảnh hưởng là đủ: với BE là người còn lại của cặp BE; với CI/deploy là Đạo; với `Models/` và schema là Tuấn. Báo nhóm 1 câu sau khi merge. |
| **Liên quan FE hoặc nghiệp vụ** | Đổi contract API, đổi format lỗi/phân trang, hiểu lại một BR | Người làm BE + người làm FE của use case đó | Sửa `api-contract.md`/use case trong cùng PR, người FE tương ứng approve (hoặc đồng ý trong PR). |

Ghi quyết định dùng chung vào tài liệu liên quan (file này, `api-contract.md`, `srs/`), không chỉ để trong chat.

### 0.3 Khi không đồng ý
1. Bàn ngay trong PR, mỗi bên nêu lý do và tài liệu (BR/FR/mục trong file này) làm căn cứ.
2. Sau **24 giờ** chưa thống nhất: người phụ trách phần bị ảnh hưởng (theo bảng 0.2) quyết. Hai người đều là người phụ trách thì chọn cách **đơn giản hơn, chạy được ngay**, ghi lại để xem lại sau mốc.
3. Gần mốc (trong 2 ngày trước M1/M2/M3): ưu tiên cách đã có sẵn hoặc ít thay đổi nhất; cải tiến để sau mốc.

Ý kiến chỉ là sở thích (style, đặt tên khác mà không sai quy ước) thì là **nit**: tác giả tự chọn, không chặn merge.

---

## 1. Công cụ
- .NET SDK 10, IDE tùy chọn (Visual Studio 2026 / Rider / VS Code).
- SQL Server chạy local (container Docker hoặc SQL Server Express) hoặc DB dev riêng trên cloud. **Không** dùng DB production để dev.
- Tool .NET của repo (`dotnet-ef`, `reportgenerator`) khai báo trong `dotnet-tools.json`: chạy `dotnet tool restore`.
- Git, tài khoản GitHub đã được thêm vào repo.

## 2. Cấu hình và bí mật
- `appsettings.json` chỉ chứa giá trị không bí mật.
- Local dùng **user-secrets**:
  ```bash
  dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=sevent;User Id=<user>;Password=...;TrustServerCertificate=True"
  dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên tối thiểu 32 ký tự>"
  dotnet user-secrets set "Seed:DemoPassword" "<mật khẩu tài khoản demo, theo BR-05>"   # chỉ cần khi chạy seed
  ```
- Trên VPS deploy (`doc/deploy.md`) giá trị nằm trong file `.env` cạnh `compose.yaml`, đưa vào container thành biến môi trường: `ConnectionStrings__Default`, `Jwt__Key`, `Cors__AllowedOrigins__0`, `Seed__DemoPassword` (khi seed).
- **Seed dữ liệu demo (NFR-08):** sau `dotnet ef database update`, chạy `dotnet run --project Event-Registration-and-Attendance-Management-System-Backend -- --seed`. Chỉ ghi vào DB trống (DB đã có người dùng hoặc sự kiện thì bỏ qua), xong thì thoát. Ngày sự kiện tính theo ngày chạy (4 sự kiện đã qua, 1 đã hủy, 4 sắp tới, 1 nháp). Tài khoản demo, cùng mật khẩu `Seed:DemoPassword`: `admin@example.com`, `organiser1@example.com`, `organiser2@example.com`, `staff1@example.com`, `staff2@example.com`, `speaker1@example.com`, `speaker2@example.com`, `participant01@example.com` … `participant80@example.com`. Code ở `Models/Seed/DemoSeeder.cs`.

## 3. Cấu trúc thư mục (mặc định)
Một project Web API, chia theo lớp. Thêm project mới (class library) là quyết định **dùng chung** (mục 0.2).

```
Event-Registration-and-Attendance-Management-System-Backend/
├── Controllers/        # Nhận request, gọi service, trả response. Không chứa logic nghiệp vụ.
├── Services/           # Logic nghiệp vụ (BR-xx). Mỗi nhóm chức năng 1 thư mục con (Events/, Registrations/...) chứa cặp IXxxService + XxxService.
├── Repositories/      # Truy vấn DB qua AppDbContext. Mỗi nhóm chức năng 1 thư mục con (Events/, Registrations/...) chứa cặp IXxxRepository + XxxRepository.
├── Models/
│   ├── AppDbContext.cs
│   ├── Configurations/ # IEntityTypeConfiguration<T> cho từng entity (khóa, index, check).
│   ├── Migrations/     # Do dotnet-ef sinh ra, không sửa tay trừ khi thật cần.
│   └── Seed/           # Seed data (NFR-08).
├── Entities/           # Lớp ánh xạ bảng: User, Event, Session, Registration, ...
├── Dtos/               # Request/Response theo use case và api-contract.md, chia thư mục con theo nhóm (Events/, Registrations/...).
├── Common/
│   ├── Errors/         # AppException, ErrorCodes.
│   ├── Paging/         # PagedRequest, PagedResult<T>.
│   └── Auth/           # Hằng số role, helper lấy user hiện tại, kiểm tra sở hữu.
├── Middleware/        # Middleware dùng chung, ví dụ xử lý lỗi thành ProblemDetails.
├── Xml/                # Xsd, import/export XML.
├── Reports/            # Truy vấn tổng hợp.
└── Program.cs
doc/                    # README.md, srs/, api-contract.md, CONTRIBUTING.md, database/, xml/ ...
```

- Luồng gọi: controller → service → repository → `AppDbContext`.
- Truy vấn DB nằm trong `Repositories/` (mỗi nhóm chức năng 1 thư mục con chứa cặp `IXxxRepository` + `XxxRepository`); controller và service không dùng `AppDbContext` trực tiếp.
- Đổi mẫu cho **cả project** (ví dụ bỏ lớp Repository, đổi tên `Models/`) là quyết định **dùng chung**: PR riêng, có lý do, 1 approve của người BE còn lại, sửa mục này trong cùng PR.

## 4. Quy ước code C# (mặc định)
- Theo quy ước chuẩn của .NET: `PascalCase` cho class, method, property; `camelCase` cho biến cục bộ, tham số; `_camelCase` cho field private; interface bắt đầu bằng `I`.
- Mỗi file 1 class public, tên file trùng tên class (enum nhỏ đi kèm có thể để chung file).
- Bật `Nullable`; không dùng `!` để tắt cảnh báo nếu chưa chắc giá trị khác null.
- Method truy cập DB là `async`, nhận `CancellationToken ct`, tên kết thúc bằng `Async`.
- Đọc dữ liệu thì dùng `AsNoTracking()` và `Select` thẳng ra DTO; không trả entity ra ngoài controller.
- Role, trạng thái dùng `enum` C# lưu dạng chuỗi (`HasConversion<string>()`), không viết chuỗi rời rạc `"Confirmed"` trong code.
- Thời gian: kiểu `DateTimeOffset` UTC, lấy qua `TimeProvider` inject để test được BR liên quan thời gian; không dùng `DateTime.Now`.
- Comment tiếng Việt hoặc tiếng Anh đều được, chỉ viết khi giải thích **tại sao**. Chỗ cài đặt một BR thì ghi mã: `// BR-23: tự động đẩy danh sách chờ`.
- Namespace theo thư mục, gốc `SEvent` (`SEvent.Services.Events`, `SEvent.Repositories.Events`, `SEvent.Controllers`…), file-scoped namespace.
- Lint: `.editorconfig` + .NET analyzer (`Directory.Build.props`, `AnalysisLevel=latest-recommended`). CI build với `-warnaserror` nên mọi cảnh báo đều làm đỏ CI. Tắt rule thì ghi lý do trong `.editorconfig`.
- Chạy `dotnet format` trước khi commit.

## 5. Database và EF Core
- Tên bảng, cột trong DB là `snake_case` (`EFCore.NamingConventions`, `UseSnakeCaseNamingConvention()`); trong C# là PascalCase.
- Thiết kế gốc: `doc/database/sevent_schema.sql`. Entity và migration phải khớp file này. Đổi thiết kế thì sửa file SQL + ERD trong **cùng PR** với migration. Ai cần đổi schema thì tự thêm migration và báo Tuấn (người phụ trách `Models/`) trong PR.
- Mỗi PR tối đa 1 migration, tên rõ nghĩa: `dotnet ef migrations add AddFeedbacksTable`.
- Trước khi tạo migration: pull `main` mới nhất. Trùng migration thì người merge sau xóa migration của mình và tạo lại.
- Thao tác ghi nhiều bảng (đổi trạng thái + lịch sử, đăng ký + đẩy waitlist, nhập XML) nằm trong 1 transaction (`BeginTransactionAsync`).

## 6. API
- Theo đúng `api-contract.md` (method, đường dẫn) và dữ liệu/lỗi ghi trong use case. Thấy contract chưa hợp lý thì sửa contract trong PR và báo FE (mục 0.2), **không** tự trả khác đi.
- Route: danh từ số nhiều, chữ thường, gạch ngang: `/api/events/{id}/status-history`. Hành động không phải CRUD dùng `POST /.../{hành-động}`: `/cancel`, `/check-in`, `/finalize`, `/issue`.
- Controller kế thừa `ControllerBase`, có `[ApiController]`, `[Route("api/...")]`, khai báo `[Authorize(Roles = ...)]` ở từng action theo cột "Quyền" của contract. Endpoint Public ghi rõ `[AllowAnonymous]`.
- Kiểm tra sở hữu (Organiser/Staff/Speaker/Participant) đặt trong **service**, không chỉ dựa vào `[Authorize]`. Sai sở hữu `403`, không tồn tại `404` (BR-04).
- Mỗi action có `[ProducesResponseType]` cho các mã thành công và lỗi chính để Swagger hiển thị đúng.

## 7. Validation và xử lý lỗi
- Validate request bằng DataAnnotations trên DTO (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]`…) cho lỗi định dạng; quy tắc cần đọc DB (trùng tên, sức chứa, trạng thái) kiểm tra trong service.
- Lỗi nghiệp vụ: `throw new AppException(ErrorCodes.RegistrationClosed, "Đã quá hạn đăng ký.")`. Middleware chung đổi exception thành ProblemDetails đúng format trong contract mục 1.4. Không `try/catch` để trả lỗi trong controller.
- Thông báo lỗi trả ra ngoài viết tiếng Việt, rõ ràng, không lộ chi tiết kỹ thuật (tên bảng, câu SQL, stack trace).
- Lỗi vi phạm unique/foreign key (`DbUpdateException`) được middleware đổi thành `409 CONFLICT`, làm lưới an toàn; service vẫn kiểm tra trước.

## 8. Test
- Project test: `SEvent.Tests` (xUnit). Integration test dùng `SEvent.Tests/Infrastructure/SEventApiFactory` (WebApplicationFactory).
- **Bắt buộc** có test: BR-22, BR-23, BR-24, BR-28, BR-29, BR-33, BR-34, BR-52…BR-55 và quy tắc biên (`srs/00-overview.md` mục 8). Logic khác: tác giả tự cân nhắc, ưu tiên chỗ dễ sai.
- Tên test: `Method_Condition_ExpectedResult`, ví dụ `Register_SessionFull_ReturnsWaitlisted`. Lấy tiêu chí chấp nhận trong file use case làm test case.
- Coverage: `dotnet test --settings coverage.runsettings --results-directory TestResults` (coverlet), báo cáo bằng `dotnet tool restore && dotnet reportgenerator ...` (lệnh đầy đủ ở skill `contribute` mục 4). CI đăng bảng coverage lên job summary. Chưa có ngưỡng tối thiểu; PR thêm logic thì coverage không nên giảm (giảm thì ghi lý do).
- Postman collection lưu ở `doc/postman/`, mỗi endpoint có ít nhất 1 request thành công và 1 request lỗi.

## 9. Git: branch, commit, PR, CI

Team Frontend dùng cùng quy ước branch/commit/PR (repo Frontend có `docs/CONTRIBUTING.md` và skill riêng). Claude Code đọc quy trình của repo này qua skill `.claude/skills/contribute/` (gõ `/contribute`).

### 9.1 Branch
- `main` luôn chạy được và tự deploy. Repo không bật branch protection, mọi người tự tuân thủ.
- Mỗi issue 1 branch, tách từ `main` mới nhất: `<loại>/<số-issue>-<mô-tả-ngắn>` (CI kiểm tra)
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
- Mỗi commit 1 ý; cần chữ "and" để mô tả thì nên tách.

### 9.3 Pull Request
- Tiêu đề PR theo format commit, ≤ 72 ký tự (CI kiểm tra). Mô tả (tiếng Việt) theo template `.github/pull_request_template.md`.
- PR nên dưới khoảng 400 dòng (không tính migration). Lớn hơn thì tách nếu tách được; không tách được (ví dụ entity đầu tiên cho cả schema) thì ghi lý do.
- Một PR một mục đích. Thay đổi dùng chung (mục 0.2) đi PR riêng, đừng gộp vào PR tính năng.
- Merge bằng **Squash and merge**, người mở PR tự merge khi đủ điều kiện.

**Điều kiện merge:**

| Loại PR | Điều kiện |
|---|---|
| Thông thường (code, schema, contract) | CI xanh + **1 approve** của thành viên khác (với thay đổi dùng chung/contract: người bị ảnh hưởng theo mục 0.2) + tài liệu đã cập nhật. |
| Chỉ đổi `AI-Usage/` (ghi nhận dùng AI, mục 10) | CI xanh rồi tác giả tự merge ngay, không cần review (chốt 07/12). |
| Chỉ đổi tài liệu, skill, cấu hình công cụ (không đổi code chạy, contract, schema) | CI xanh. Vẫn mời review; quá **24 giờ** không ai review thì tác giả tự merge được, ghi "tự merge sau 24h" trong PR. |
| Hotfix khi `main` hoặc bản deploy đang hỏng | CI xanh rồi merge ngay; báo nhóm, và một người review sau trong 24 giờ (comment trên PR đã merge). Cần sửa thêm thì mở PR mới. |

### 9.4 Review
- Review trong **24 giờ**. Không kịp thì báo để người khác nhận.
- Mỗi review có **ít nhất 1 nhận xét cụ thể** tại `file:line` (không chỉ "LGTM"), vì thầy chấm bằng chứng peer review. Không cần comment khen; không có gì cần sửa thì để nit hoặc câu hỏi cụ thể.
- Phân loại nhận xét:
  - **Bắt buộc sửa**: sai nghiệp vụ/contract, lỗi bảo mật, CI đỏ, thiếu test bắt buộc, vi phạm quy tắc cứng (mục 0.1), thay đổi dùng chung chưa có người bị ảnh hưởng đồng ý. Chỉ những mục này mới **Request changes**.
  - **Nên sửa**: lệch quy ước mặc định mà không ghi lý do, khó bảo trì. Tác giả sửa hoặc trả lời lý do; không chặn merge.
  - **Nit**: sở thích; tác giả tự chọn.
- Bất đồng xử lý theo mục 0.3.

### 9.5 Issue
- Mỗi việc là 1 issue, có người được assign, nhãn (`backend`, `frontend`, `docs`, `bug`, `feedback`) và milestone (M1 09/12, M2 16/12, M3 23/12) nếu có.
- Góp ý cho nhau hằng tuần bằng issue nhãn `feedback`.

### 9.6 CI (GitHub Actions)
| Workflow | Check | Nội dung |
|---|---|---|
| `.github/workflows/ci.yml` | `build` | `dotnet restore` → `dotnet format --verify-no-changes` → `dotnet build -c Release -warnaserror` → `dotnet test` + coverage |
| `.github/workflows/pr-checks.yml` | `pr-lint` | Tiêu đề PR theo Conventional Commits; tên branch `<loại>/<số-issue>-<mô-tả>` |

- Chạy các lệnh trên ở local trước khi push. CI đỏ thì không xin review.
- Claude Code: `/create-pr` để chuẩn bị và mở PR, `/review-pr <số>` để review PR, `/fix-pr <số>` để tác giả xử lý góp ý review.
- Sửa workflow bằng PR loại `ci` (thay đổi dùng chung, Đạo approve). `pr-checks.yml` dùng chung với repo Frontend: sửa thì sửa cả 2 bản cho giống nhau.
- Repo không bật branch protection: GitHub không tự chặn merge khi CI đỏ, nên người merge tự kiểm tra điều kiện ở mục 9.3.

## 10. Dùng AI
- Code từ AI phải được đọc hiểu, chạy thử, có test trước khi commit; người commit chịu trách nhiệm giải thích được khi bảo vệ.
- Không đưa mật khẩu, khóa API, chuỗi kết nối, dữ liệu cá nhân thật cho AI.
- Mọi lần dùng AI ghi vào `AI-Usage/` theo mục III của Project objective (cấu trúc ở `AI-Usage/README.md`); Claude Code ghi bằng skill `/ai-usage`. Ghi trong cùng PR với phần việc, commit riêng `docs(ai): ...`.

## 11. Definition of Done
Một issue chỉ được đóng khi:
- [ ] Code theo quy ước trên (hoặc đã ghi lý do lệch), `dotnet build` không cảnh báo.
- [ ] Đúng contract; Swagger hiển thị đủ.
- [ ] Có test cho BR bắt buộc liên quan, CI xanh.
- [ ] Có ít nhất 1 request mẫu trong Postman collection (nếu có endpoint mới).
- [ ] PR đã merge theo mục 9.3; đã deploy và thử trên môi trường deploy (nếu đổi code chạy).
