# AI progress timeline

Theo mẫu mục VIII của Project objective (Initial state, AI action, AI output, Human evaluation, Decision, Implementation, Verification, Reflection). Mỗi mục ứng với 1 ID trong [`01-ai-tool-register.md`](01-ai-tool-register.md); đánh giá chi tiết ở [`04-output-evaluation.md`](04-output-evaluation.md), kiểm chứng ở [`05-human-verification.md`](05-human-verification.md).

## 07/12/2026 – Đạo (Claude Code)

### AI-DAO-001 · Review PR #107
- **Initial state:** Tuấn mở PR #107 (12 entity, AppDbContext, migration đầu), cần peer review có nhận xét cụ thể.
- **AI action:** Claude Code, skill `review-pr`, prompt P01.
- **AI output:** chạy format/build/test/`has-pending-model-changes` trên worktree riêng; đối chiếu schema với `sevent_schema.sql` cũ; nháp 8 comment, kết luận Request changes vì PR gộp thêm lớp Repository và đổi `Data/` → `Models/`, trái quy tắc "không dùng Repository".
- **Human evaluation:** Đạo đọc bản nháp, chọn đăng nguyên (P02). Trước khi đăng, AI phát hiện 2 số dòng lệch so với diff và sửa.
- **Decision:** Accepted lúc đăng; về sau **Modified** (AI-DAO-007).
- **Implementation:** review trên PR #107.
- **Verification:** số dòng của từng comment được kiểm tra với diff trước khi gọi API.
- **Reflection:** AI bám chặt quy tắc đang ghi trong tài liệu; quy tắc nhóm chưa chắc là đúng nhất, nên cần người quyết.

### AI-DAO-002 · Skill `/fix-pr`
- **Initial state:** có skill tạo PR và review PR, chưa có quy trình cho tác giả xử lý góp ý.
- **AI action:** prompt P03.
- **AI output:** `.claude/skills/fix-pr/SKILL.md`: gom thread chưa resolve, phân loại theo tài liệu, commit một mục đích, tách PR không force push, trả lời từng thread.
- **Human evaluation:** Đạo đọc, đồng ý.
- **Decision:** Accepted.
- **Implementation:** PR #109.
- **Verification:** CI xanh; skill được Claude Code nhận (`/fix-pr` xuất hiện trong danh sách).
- **Reflection:** —

### AI-DAO-003 · Bỏ comment khen trong review
- **Initial state:** skill `review-pr` bảo AI luôn chỉ ra phần làm tốt; review #107 có 2 comment khen.
- **AI action:** prompt P04.
- **AI output:** sửa skill: không comment khen, nếu không có gì sửa thì dùng nit/câu hỏi cụ thể.
- **Human evaluation:** Đạo thấy comment khen làm loãng review, không phải bằng chứng peer review có giá trị.
- **Decision:** **Modified** (người đổi hành vi mặc định của AI).
- **Implementation:** PR #110; 2 comment khen trên #107 bị xóa ở AI-DAO-007.
- **Verification:** CI xanh.
- **Reflection:** cách viết review mặc định của AI không hợp với tiêu chí chấm của thầy; cần ghi rõ vào skill.

### AI-DAO-004 · Bỏ graphify
- **Initial state:** repo có skill/hook graphify; hook lỗi trên máy không cài graphify.
- **AI action:** prompt P07.
- **AI output:** xóa skill, `.claude/settings.json` (chỉ có hook graphify), `.claude/CLAUDE.md`, mục graphify trong `CLAUDE.md`.
- **Human evaluation:** Đạo đồng ý phạm vi xóa.
- **Decision:** Accepted.
- **Implementation:** PR #112.
- **Verification:** `git grep -i graphify` rỗng; CI xanh.
- **Reflection:** —

### AI-DAO-005 · CONTRIBUTING v2.0
- **Initial state:** nhiều quy tắc yêu cầu "nhóm thống nhất", dễ kẹt gần mốc (ví dụ tranh luận Repository ở #107).
- **AI action:** prompt P08.
- **AI output:** quy tắc cứng (9 điều) / mặc định (được lệch nếu ghi lý do); quyết định theo mức ảnh hưởng; xử lý bất đồng sau 24h; điều kiện merge theo loại PR; đồng bộ `CLAUDE.md` và skill.
- **Human evaluation:** Đạo đọc bản v2.0. AI khuyên chờ review (vì đổi quy trình cả nhóm); Đạo quyết định merge ngay (P09).
- **Decision:** **Modified** (khuyến nghị chờ review bị người bỏ qua).
- **Implementation:** PR #114.
- **Verification:** CI xanh; các tham chiếu `CONTRIBUTING` trong skill được rà bằng `grep`.
- **Reflection:** cần báo cả nhóm khi đổi quy trình mà chưa có review.

### AI-DAO-006 · Squash and merge
- **Initial state:** chưa rõ Squash and merge khác merge thường thế nào.
- **AI action:** prompt P13.
- **AI output:** giải thích bằng ví dụ PR #107 (8 commit → 1), so sánh 3 cách merge, lưu ý xóa branch sau khi squash.
- **Decision:** Accepted (learning only, không đổi code).
- **Verification:** —
- **Reflection:** —

### AI-DAO-007 · Chỉnh và approve review #107
- **Initial state:** sau CONTRIBUTING v2.0, đổi cấu trúc là thay đổi dùng chung, chỉ cần người bị ảnh hưởng (Đạo) đồng ý.
- **AI action:** prompt P10–P12.
- **AI output:** hỏi Đạo có đồng ý cấu trúc không → Đạo đồng ý cả Repository và `Models/`; AI xóa 2 comment khen, trả lời 3 thread, đăng review mới (chỉ còn chặn vì conflict với `main`). Sau khi Tuấn giải conflict: đối chiếu từng dòng, approve kèm 1 câu hỏi về transaction khi service không dùng `AppDbContext`.
- **Human evaluation:** quyết định giữ Repository là của Đạo, **đảo ngược** kết luận ban đầu của AI.
- **Decision:** **Modified**.
- **Implementation:** review trên #107.
- **Verification:** CI xanh, PR mergeable; merge commit không đổi code (so sánh diff).
- **Reflection:** AI review trong cùng phiên đã viết CONTRIBUTING v2.0 (chưa đúng yêu cầu "session mới" của skill); đã ghi rõ trong tóm tắt cho người dùng.

### AI-DAO-008…011 · Việc M1 (H2, H4, Auth, Docker)
- **Initial state:** #107 merge xong; các issue M1 của Đạo: #78, #80, #87, #94.
- **AI action:** prompt P14–P15.
- **AI output:** 4 PR: #117 quy ước API; #118 Common (ProblemDetails, phân trang, `ICurrentUser`); #119 Auth (JWT access + refresh audience riêng, BCrypt, chống dò email bằng hash giả); #120 Docker (multi-stage, migration bundle).
- **Human evaluation:** AI hỏi trước có merge #107 không và phạm vi làm; Đạo cho biết Tuấn đã merge. Các PR để người khác review, chưa merge.
- **Decision:** Deferred – chờ reviewer (Tuấn, FE) trước khi coi là Accepted.
- **Implementation:** #117, #118, #119, #120.
- **Verification:** format + build `-warnaserror` + 45 test pass (coverage 90.5%); CI xanh ở #117, #118, #120. AI tự phát hiện và sửa tiêu đề #117 dài hơn 72 ký tự. **Chưa kiểm chứng:** `docker compose up` thật (daemon tắt) – ghi rõ trong PR #120.
- **Reflection:** PR #118, #119 vượt 400 dòng (gần nửa là test), đã ghi lý do theo CONTRIBUTING 9.3.

### AI-DAO-012 · Rà mô hình tài khoản/role
- **Initial state:** nghi ngờ Organiser/Staff/Speaker/User đang bị cấn.
- **AI action:** prompt P16 (plan mode).
- **AI output:** chỉ ra 5 chỗ cấn (A1 một role, BR-07 `managed_by_id`, Organiser đặt mật khẩu hộ, BR-54 tài khoản chết, Swagger chỉ ở Development); đề xuất: nhiều role trên 1 tài khoản, bỏ `managed_by_id`, tài khoản chưa kích hoạt tự kích hoạt bằng Đăng ký, Staff không tự check-in, Swagger mọi môi trường.
- **Human evaluation:** Đạo (1) bác bỏ việc chọn giữa 3 hướng AI đưa ra, yêu cầu bám `Project objective.docx` → AI đọc đề, thấy 5 role là bắt buộc nên bỏ hướng "chỉ phân công theo sự kiện"; (2) yêu cầu xem lại cách xử lý email chưa có tài khoản → AI đổi từ "Organiser đặt mật khẩu" sang "tài khoản chưa kích hoạt"; (3) từ chối plan lần đầu, đổi phạm vi từ "trong trường" sang nền tảng sự kiện thông thường.
- **Decision:** **Modified** (3 lần).
- **Implementation:** issue #121, PR #122 (tài liệu), #117 (contract `roles` mảng). DB/Auth/Swagger làm ở PR sau.
- **Verification:** đối chiếu với Project objective (5 role, demo account mọi role, Swagger); `grep` không còn quy tắc cũ ngoài lịch sử quyết định. Cần Tuấn + 1 bạn FE approve.
- **Reflection:** AI ban đầu giữ nguyên giả định "trong trường" của SRS; đọc đề gốc trước khi đề xuất sẽ tránh được 1 vòng sửa.

### AI-DAO-013 · Thư mục AI-Usage
- **Initial state:** chưa có thư mục AI-Usage; issue #103 (Tuấn gom).
- **AI action:** prompt P17.
- **AI output:** khung 5 file + prompt log theo người, ghi phần của Đạo ngày 07/12.
- **Human evaluation:** Đạo đọc lại và kiểm chứng, gồm prompt log, trước khi push (xác nhận 14/12). Reflection do người viết.
- **Decision:** Modified (bám đúng 7 mục của đề theo yêu cầu của Đạo).
- **Implementation:** PR `docs(ai)` này.
- **Verification:** prompt log đối chiếu với lịch sử phiên; không chứa email, mật khẩu, khóa.
- **Reflection:** —

### AI-DAO-015 · Migration `user_roles`
- **Initial state:** plan thiết kế tài khoản (#121) đã được Đạo duyệt; DB còn `users.role` đơn và `managed_by_id`.
- **AI action:** Claude Code, P16b.
- **AI output:** entity `UserRole`, migration `UserRolesAndActivation`, `sevent_schema.sql` sinh lại, ERD thêm bảng `user_roles`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred – chờ review và chạy migration thật.
- **Implementation:** PR #124.
- **Verification:** build, 4 test, `has-pending-model-changes` sạch. Migration do EF sinh xóa cột `role` trước khi chép dữ liệu; AI tự phát hiện và sắp lại. **Chưa** chạy trên SQL Server.
- **Reflection:** —

### AI-DAO-016 · `ICurrentUser` nhiều role
- **Initial state:** `ICurrentUser.Role` chỉ đọc 1 role, trái thiết kế nhiều role (#121).
- **AI action:** Claude Code, P16b.
- **AI output:** `Roles`, `IsInRole(Role)`; test tài khoản `Participant` + `Staff`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred – chờ Tuấn xem lại.
- **Implementation:** commit `ca13e13` trên PR #118.
- **Verification:** 30/30 test.
- **Reflection:** —

### AI-DAO-017 · Swagger mọi môi trường
- **Initial state:** chỉ có `/openapi/v1.json` khi Development, đề và NFR-03 yêu cầu Swagger trên bản deploy.
- **AI action:** Claude Code, P16b.
- **AI output:** `MapOpenApi()` ở mọi môi trường + Swagger UI tại `/swagger`; test Production.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred – chờ review.
- **Implementation:** PR #125.
- **Verification:** 6/6 test, CI xanh.
- **Reflection:** —

### AI-DAO-018 · Xử lý review #117, #118
- **Initial state:** Tuấn review #117 (Comment: thời hạn token phải nằm ở BR-03, hỏi shape của refresh) và approve #118 (2 điểm: tràn số khi phân trang, lỗi SQL 547).
- **AI action:** Claude Code, skill `fix-pr`, P20–P23.
- **AI output:** bảng xử lý 4 thread; khi Đạo yêu cầu phân tích sâu hơn (P21), AI mở rộng mục 4 (tách 3 trường hợp của lỗi 547 thay vì chỉ CHECK, hàm thuần `DbConflictClassifier` để test được) và giải thích vì sao không dùng `[Range]` cho trang và không xoay vòng refresh token. 5 commit, trả lời 4 thread.
- **Human evaluation:** Đạo yêu cầu phân tích sâu hơn trước khi đồng ý (P21), duyệt kế hoạch (P22), duyệt nội dung trả lời và cho push (P23).
- **Decision:** Accepted.
- **Implementation:** `cf0d669`, `a543c86` (#117); `7a6c94e`, `c25d1c5` (#118); `46f95c6` (#119).
- **Verification:** format, build `-warnaserror`; 37 test (#118), 45 test (#119); CI xanh #117, #118. Chờ Tuấn review lại.
- **Reflection:** —

### AI-DAO-019 · Ghi AI-Usage bằng skill
- **Initial state:** các việc AI-DAO-015…018 chưa được ghi.
- **AI action:** Claude Code, skill `ai-usage`, P24–P25.
- **AI output:** các dòng mới ở 7 file; cập nhật kiểm chứng của AI-DAO-008, 009, 013.
- **Human evaluation:** Đạo không xác nhận từng dòng, yêu cầu đẩy luôn (P25). AI không push thẳng `main` vì là quy tắc cứng (CONTRIBUTING 0.1), thay bằng ngoại lệ merge ngay cho PR chỉ đổi `AI-Usage/`.
- **Decision:** Modified.
- **Implementation:** PR này.
- **Verification:** `grep` không có dữ liệu nhạy cảm.
- **Reflection:** —

### AI-DAO-020 · Fix-pr vòng 2 và merge PR đã approve
- **Initial state:** Tuấn review #119, #120, #122 (Request changes vì lỗ hổng chiếm tài khoản chưa kích hoạt), #124, #125 (approve), và đã approve #118.
- **AI action:** Claude Code, skill `fix-pr`, P26–P29.
- **AI output:** merge #118 và #125 (giải conflict `Program.cs`, sửa nit đường dẫn tương đối trước khi merge); đưa 2 phương án cho lỗ hổng #122; BR-08 mã kích hoạt + cột `activation_code_hash` (sinh lại migration của #124, giữ thứ tự chép dữ liệu); `Down` dùng hash BCrypt hợp lệ; `JwtOptions` một nguồn và kiểm tra hạn refresh bằng `TimeProvider` (#119); ghi chú `sa` (#120); trả lời 9 thread; PR #130 cho câu A4 bị sót.
- **Human evaluation:** Đạo chọn "mã kích hoạt" và tự bật Docker (P28); trả lời bạn FE đã approve và merge #122 (P29). Tuấn kiểm tra lại #122 sau `95b707c`, `3efb7c7` và approve.
- **Decision:** Accepted.
- **Implementation:** #118, #125 merged; commit trên #119, #120, #122, #124; PR #130.
- **Verification:** 39 test (#124), 58 test (#119), CI xanh; `has-pending-model-changes` sạch. **Chưa** chạy migration Up/Down và `docker compose up` (Docker daemon tắt).
- **Reflection:** —

### AI-DAO-021 · Ghi AI-Usage
- **Initial state:** AI-DAO-020 chưa được ghi.
- **AI action:** Claude Code, skill `ai-usage`, P29.
- **AI output:** dòng mới ở 01–05 và 08 không đổi (không có Modified/Rejected mới).
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** PR này.
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 07/12/2026 – Tuấn (Claude Code)

### AI-TUAN-006 · Đặc tả báo cáo (#101)
- **Initial state:** BR mục 10 chỉ có phần tối thiểu, trỏ tới `report-spec.md` chưa tồn tại; #86 (API báo cáo) và màn dashboard của Khải cần công thức chi tiết.
- **AI action:** Claude Code, skill `/contribute`, `/create-pr`, `/ai-usage`, prompt P01–P03.
- **AI output:** chọn #101 là issue duy nhất không phụ thuộc người khác; hỏi 3 điểm chưa rõ (chứng nhận theo phiên/sự kiện, trend có tính `Cancelled` không, dạng tỷ lệ); viết `doc/srs/report-spec.md`, `doc/database/report-example-data.sql`; phát hiện FR-AD-08 dùng `totalItems` trái contract (`totalCount`).
- **Human evaluation:** Tuấn chọn cả 3 phương án AI khuyến nghị (P02), đọc spec và bảng tính tay, đồng ý mô tả PR (P03).
- **Decision:** Accepted.
- **Implementation:** issue #101, nhánh `docs/101-report-spec`, commit `217a1d8`, `16f1653`.
- **Verification:** dựng DB tạm trên SQL Server local, chạy schema + dữ liệu ví dụ + 3 khối SQL (4 kiểu nhóm, Organiser, khoảng rỗng, 3 ca drill-down): khớp từng ô bảng tính tay. `dotnet build -c Release -warnaserror` sạch, `dotnet test` 39/39. Chưa đối chiếu với API (chưa có #86); các điểm *(đề xuất)* chưa được Khải (FE) đồng ý.

## 09/12/2026 – Tuấn (Claude Code)

### AI-TUAN-007 · Kiểm tra tắt "Generated with Claude Code"
- **Initial state:** Tuấn không muốn commit/PR/comment có dòng "Generated with Claude Code"; bản Claude Code desktop vẫn thêm.
- **AI action:** Claude Code, prompt P01–P02.
- **AI output:** xác nhận `~/.claude/settings.json` có `attribution.commit` và `attribution.pr` rỗng, skill trong repo cấm footer; comment PR không có setting riêng. Nêu 4 nguyên nhân có thể cho bản desktop (chạy cloud, bản cũ dùng `includeCoAuthoredBy`, mở thư mục khác, model tự thêm).
- **Human evaluation:** Tuấn chưa gửi lại thông tin để xác định nguyên nhân.
- **Decision:** Learning only.
- **Implementation:** không đổi code.
- **Verification:** AI đọc file cấu hình local. Nguyên nhân phía desktop chưa xác minh.
- **Reflection:** —

### AI-TUAN-008 · Fix-pr theo góp ý của Đạo (#127, #132–#137)
- **Initial state:** Đạo (`the-daonm`) review 7 PR của Tuấn, mỗi PR 1 thread (3 "Nên sửa", 3 nit, 1 câu hỏi) + 1 ghi chú trong review body #127. Không có `CHANGES_REQUESTED`, CI không đỏ.
- **AI action:** Claude Code, skill `/fix-pr`, prompt P03–P10.
- **AI output:** bảng xử lý 9 mục; giải thích theo câu hỏi của Tuấn (P04); sửa #127 (chặn 0 `availableSeats` từng phiên ở danh sách + test), #132 (doc `max(0, …)`), #135/#136 (mở transaction qua repository, service bỏ `AppDbContext`), #137 (mật khẩu demo theo BR-05 + test); trả lời #133, #134, #137 (mã đăng ký).
- **Human evaluation:** Tuấn lúc đầu phản đối chặn âm ở #127 vì nghĩ sẽ đẩy người sang phiên khác; sau khi AI giải thích đó chỉ là số hiển thị thì đồng ý. #133 Tuấn yêu cầu tránh sửa doc → chỉ trả lời thread. #135 chọn sửa (a). #137 giữ seed cố định cho mã đăng ký với lý do riêng. Tuấn yêu cầu chạy test và chạy compose trước khi push; Tuấn đã đọc hết code thay đổi.
- **Decision:** Modified (#133), Rejected (#137 mã đăng ký), còn lại Accepted. Chờ Đạo review lại: Deferred.
- **Implementation:** merge `origin/main` vào 4 nhánh code; commit `faf7640` (#127), `bfb7290` (#132), `1b4dfd9` (#135), `f7da81d` (#136), `491b81e` (#137); xóa dòng lưu ý cũ về `User.Role` trong mô tả #127; trả lời 7 thread; re-request `the-daonm`.
- **Verification:** trên checkout LF sạch: `dotnet format --verify-no-changes` 0 lỗi, `build -c Release -warnaserror` sạch, test 75/75 (#127), 58/58 (#135), 76/76 (#136), 46/46 (#137). Compose SQL Server 2022 với dữ liệu thử (phiên capacity 2 có 3 lượt + phiên 50 chỗ trống): `GET /api/events` trả `availableSeats` 50 (code cũ 49), chi tiết 0 và 50. GitHub CI `build` + `pr-lint` xanh trên #127, #135, #136, #137; #132 chưa có CI (base `feat/82-events-api`). #135/#136 không chạy lại trên SQL Server.
- **Reflection:** —

### AI-TUAN-009 · Ghi AI-Usage
- **Initial state:** AI-TUAN-007, AI-TUAN-008 chưa được ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P11–P12.
- **AI output:** các dòng trong file 01–05, 08 và prompt log `tuan/2026-12-09-claude-code.md`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR này.
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 10/12/2026 – Đạo (Claude Code)

### AI-DAO-022 · Merge #119 và review lại 6 PR của Tuấn
- **Initial state:** #119 đã được Tuấn approve, CI xanh. Tuấn đã sửa theo review vòng trước của Đạo trên #127, #132, #134–#137 (AI-TUAN-008) và chờ review lại.
- **AI action:** Claude Code, prompt P01–P03, skill `/review-pr`.
- **AI output:** squash merge #119; bảng đối chiếu từng thread vòng trước với commit sửa; nháp review Approve cho 6 PR, mỗi PR 1 comment theo dòng (conflict `Program.cs` với `main` sau #119; #132 nit ghi rõ cách tính `availableSeats` ở FR-PA-02).
- **Human evaluation:** Đạo yêu cầu dùng skill có sẵn (P02) thay vì làm tự do; đồng ý bản nháp và đăng Approve (P03). Đạo chưa tự đọc lại code của các PR trong phiên này.
- **Decision:** Modified (đổi sang quy trình skill), nội dung review Accepted.
- **Implementation:** merge #119 (`f686ebe`); 6 review Approve trên #127, #132, #134, #135, #136, #137.
- **Verification:** gộp thử từng PR với `main` mới trên worktree tạm: `dotnet format` qua, build không lỗi biên dịch, test 99 (#127), 80 (#134), 82 (#135), 100 (#136), 70 (#137) đều pass; gộp cả 5 PR cùng lúc 179/179 pass. Kiểm tra tài khoản seed (#137) đăng nhập được với auth #119 (`IsActivated` dựa trên `PasswordHash`). Không chạy trên SQL Server. AI tự phát hiện: head #127 đã đổi sang `dc47bb5` (Tuấn merge `main`) trước khi đăng; AI kiểm tra lại sau khi đăng, commit đó chỉ gộp `main` và giải conflict `Program.cs` đúng, nhưng CI `build` đỏ vì `NU1903` (xem AI-DAO-023).
- **Reflection:** —

### AI-DAO-023 · Ghim bản vá Microsoft.Bcl.Cryptography
- **Initial state:** advisory GHSA-jhxf-6qff-p2jg (công bố 10/12) cho `Microsoft.Bcl.Cryptography` ≤ 10.0.15; project kéo 10.0.2 qua `IdentityModel` 8.19.2. CI build `-warnaserror` nên `NU1903` thành lỗi (run 48499705619 của #127).
- **AI action:** Claude Code, prompt P03, skill `/create-pr`.
- **AI output:** issue #139; thêm `PackageReference` trực tiếp bản 10.0.16 kèm comment lý do trong csproj API.
- **Human evaluation:** Đạo đồng ý tạo PR (P03); đọc và kiểm chứng diff trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** commit `fdc80be`, nhánh `chore/139-pin-bcl-cryptography`.
- **Verification:** `dotnet restore` không còn `NU1903`; `dotnet format --verify-no-changes` qua; `dotnet build -c Release -warnaserror` 0 lỗi; 63/63 test, line coverage 90.8%; `dotnet nuget why` cho project test chỉ còn 10.0.16. Runtime trên server deploy (≤ 10.0.15 cũng bị advisory) **chưa** kiểm tra.
- **Reflection:** —

### AI-DAO-024 · Ghi AI-Usage
- **Initial state:** AI-DAO-022, AI-DAO-023 chưa được ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P03.
- **AI output:** các dòng trong file 01–06, 08 và prompt log `dao/2026-12-10-claude-code.md`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** PR #139 (commit riêng `docs(ai)`).
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

### AI-DAO-025 · API loại sự kiện (FR-AD-04)
- **Initial state:** #89 (FR-AD-04, FR-AD-05) chưa làm; `main` đã có Common (lỗi, phân trang) và auth.
- **AI action:** Claude Code, prompt P04. AI tự chọn việc tiếp theo theo `doc/plan.md` tuần 2, tách #89 thành 2 PR (loại sự kiện, địa điểm).
- **AI output:** controller/service/repository/DTO cho #7–#10; 15 test tích hợp (InMemory); JSON mẫu trong FR-AD-04; `doc/postman/sevent-categories.postman_collection.json`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review). Điểm tài liệu chưa ghi, AI tự chọn và nêu trong PR: `eventCount` đếm sự kiện mọi trạng thái; `Location` của #8 trỏ về #7 vì không có endpoint xem 1 loại.
- **Implementation:** commit `d972251`, `377b1d2`, `a8abedb`, nhánh `feat/89-categories-api`.
- **Verification:** `dotnet format --verify-no-changes` qua; `dotnet build -c Release -warnaserror` 0 lỗi; 78/78 test; line coverage 92.2% (main 90.8%), các lớp mới 100%. AI tự phát hiện: analyzer chặn `ToLower()` (CA1304/CA1311/CA1862) → giữ `ToLower()` (EF dịch sang `LOWER()`) và `SuppressMessage` kèm lý do; helper test cắt chuỗi sai độ dài làm 5 test lỗi → sửa helper. Không chạy trên SQL Server.
- **Reflection:** —

### AI-DAO-026 · API địa điểm (FR-AD-05)
- **Initial state:** phần 1 của #89 (loại sự kiện) đã mở PR; địa điểm chưa làm.
- **AI action:** Claude Code, prompt P04 (tiếp tục).
- **AI output:** controller/service/repository/DTO cho #11–#15; 15 test tích hợp; JSON mẫu trong FR-AD-05; `doc/postman/sevent-venues.postman_collection.json`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review). Điểm tài liệu chưa ghi, AI tự chọn và nêu trong PR: `q` tìm trên tên + địa chỉ, lọc `minCapacity`, sắp xếp `name`/`capacity`/`createdAt`; FR-AD-05 2b chỉ xét phiên chưa bắt đầu của sự kiện chưa `Cancelled` (giống BR-19).
- **Implementation:** nhánh `feat/89-venues-api` (3 commit `feat`/`test`/`docs`).
- **Verification:** `dotnet format --verify-no-changes` qua; `dotnet build -c Release -warnaserror` 0 lỗi; 78/78 test; line coverage 92.5%, các lớp mới 100% dòng (`VenueService` 88.8% nhánh: chưa có test tăng sức chứa). Không chạy trên SQL Server.
- **Reflection:** —

### AI-DAO-027 · Review #143, #144 của Tuấn
- **Initial state:** #143 (API báo cáo #53–#56) và #144 (đưa nội dung #132 lên `main`) chưa có review.
- **AI action:** Claude Code, skill `/review-pr`, prompt P01.
- **AI output:** nháp review #143: 2 ý nên sửa (AI-Usage ghi vào file chung thay vì file `-tuan`; thiếu ảnh Swagger/Postman), 2 gợi ý (CSV injection thiếu `\t`/`\r`; chưa có test loại đã xóa mềm vẫn được tính). #144: 2 nit (`baseUrl` cổng 5000, tiêu đề commit có `(#132)`).
- **Human evaluation:** Đạo đọc nháp, đổi kết luận #144 sang Approve.
- **Decision:** Modified.
- **Implementation:** review trên #143 (Comment) và #144 (Approve).
- **Verification:** #143 gộp với `main` e6d53b7: format sạch, build `-warnaserror` 0 lỗi, 205/205 test. #144: so diff với #132 trùng khớp, gộp `main` không conflict. Không chạy trên SQL Server.
- **Reflection:** —

### AI-DAO-028 · Sửa #141, #142 theo review của Tuấn
- **Initial state:** Tuấn review Comment trên #141, #142: `eventCount` đếm cả `Draft` trên endpoint Public; FR-AD-05 2b bỏ sót phiên đang diễn ra; test dùng `DateTimeOffset.UtcNow`; P05 trùng P04 trong prompt log; thiếu ảnh Swagger; thứ tự merge.
- **AI action:** Claude Code, skill `/fix-pr`, prompt P01–P02.
- **AI output:** merge `main` vào 2 nhánh (giải conflict `Program.cs`); `VenuesApiFactory` với `FixedTimeProvider`; đổi điều kiện sang `EndAt > now` + test mới + cập nhật FR-AD-05; `eventCount` chỉ đếm `Published`/`RegistrationClosed`/`Completed` (BR-15) + cập nhật FR-AD-04; sửa ID P04, bỏ P05; trả lời 5 thread và 2 comment tổng hợp.
- **Human evaluation:** Đạo chọn phương án bỏ cả `Draft` và `Cancelled` khỏi `eventCount`.
- **Decision:** Accepted.
- **Implementation:** #141 commit `a12951f`, `ae332a8`; #142 commit `8615c3c`, `607b996`, `5173ac5`.
- **Verification:** test `Update_ReduceBelowOngoingSessionCapacity_Returns409` đỏ trên code cũ, xanh sau khi sửa; #141 194/194, #142 195/195 test; format/build sạch. Ảnh Swagger chưa có (máy không có SQL Server).
- **Reflection:** —

### AI-DAO-029 · API người dùng (FR-AD-01, FR-AD-02)
- **Initial state:** issue #88 chưa làm; endpoint #4–#6 đã có trong contract nhưng chưa có code.
- **AI action:** Claude Code, prompt P03, skill `/create-pr`.
- **AI output:** `UsersController`, `UserService`, mở rộng `UserRepository`, DTO; 14 test tích hợp; JSON mẫu trong FR-AD-01, FR-AD-02; `doc/postman/sevent-users.postman_collection.json`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review). Điểm tài liệu chưa ghi, AI tự chọn và nêu trong PR: #6 chỉ Admin, trả `id`, `fullName`, `organization`; #5 trả `201` với `Location: /api/users` và body cùng dạng dòng của #4.
- **Implementation:** nhánh `feat/88-users-api`, commit `feat`/`test`/`docs`.
- **Verification:** format sạch; build `-warnaserror` 0 lỗi; 193/193 test; line coverage 94.4% (`UsersController`, `UserRepository` 100%; `UserService` 86.6%). Không chạy trên SQL Server.
- **Reflection:** —

### AI-DAO-030 · API Staff và Speaker (FR-OR-04, FR-OR-05, FR-SP-01)
- **Initial state:** issue #90 chưa làm; bảng `event_staff`, `session_speakers`, cột `activation_code_hash` đã có.
- **AI action:** Claude Code, prompt P03.
- **AI output:** `StaffingController/Service/Repository` cho #27–#32, #34; gán theo email, tạo tài khoản chưa kích hoạt, sinh mã BR-08; 20 test; JSON mẫu FR-OR-04/05, FR-SP-01; Postman.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review). AI tự chọn và nêu trong PR: thêm trường `accountCreated`; #34 trả mọi trạng thái sự kiện kèm `eventStatus`.
- **Implementation:** PR #146 (`feat/90-staff-speakers-api`).
- **Verification:** format/build sạch; 199/199 test; coverage 94.9%. Không chạy SQL Server.
- **Reflection:** —

### AI-DAO-031 · Kích hoạt tài khoản khi Đăng ký (FR-PA-01, A4)
- **Initial state:** #146 sinh mã kích hoạt nhưng `POST /auth/register` vẫn trả `409` với mọi email đã có.
- **AI action:** Claude Code, prompt P03.
- **AI output:** `activationCode` trong `RegisterRequest`; kích hoạt tài khoản chưa kích hoạt bằng đúng mã (đặt mật khẩu, xóa mã, giữ role/phân công); 5 test; JSON mẫu FR-PA-01.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review).
- **Implementation:** PR #147 (`feat/121-account-activation`), `Refs #121`.
- **Verification:** 184/184 test; coverage 94.4%. Không chạy SQL Server.
- **Reflection:** —

### AI-DAO-032 · API điểm danh (FR-ST-01, FR-ST-03…05)
- **Initial state:** issue #91 chưa làm. FR-ST-05 ghi `attendanceRate = 92.78` (phần trăm), lệch report-spec (0–1, chốt 07/12).
- **AI action:** Claude Code, prompt P03; hỏi Đạo chốt dạng tỷ lệ (P04).
- **AI output:** `AttendanceController/Service/Repository` cho #33, #41–#43; 19 test với `FixedTimeProvider`; JSON mẫu FR-ST-01/03/04/05; Postman.
- **Human evaluation:** Đạo chốt `attendanceRate` dạng 0–1 như báo cáo.
- **Decision:** Accepted. AI tự chọn và nêu trong PR: sửa nhầm vắng không bị chặn bởi cửa sổ giờ; chốt điểm danh khi sự kiện `Completed` → `422`.
- **Implementation:** PR #148 (`feat/91-attendance-api`); sửa tiêu chí FR-ST-05.
- **Verification:** 198/198 test; coverage 94.9%; ca 07:29/07:30 có test. Không chạy SQL Server.
- **Reflection:** —

### AI-DAO-033 · Nhập/xuất XML (FR-OR-13, FR-OR-14)
- **Initial state:** issue #92 chưa làm; chưa có XSD.
- **AI action:** Claude Code, prompt P03.
- **AI output:** `Xml/registrations.xsd`; `XmlController`, `RegistrationXmlService`, `XmlRepository` cho #50–#52; `AppException.Extra` (dùng chung) để trả `stage`, `xmlErrors`; 15 test + 1 test middleware; contract mục 1.4, JSON/XML mẫu, Postman.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review; thay đổi dùng chung cần 1 người bị ảnh hưởng approve).
- **Implementation:** PR #149 (`feat/92-xml-import-export`).
- **Verification:** 195/195 test; coverage 94.7%; test XXE dùng file tạm thật, nội dung không lộ ra response. Không chạy SQL Server (UPDLOCK, transaction).
- **Reflection:** —

### AI-DAO-034 · Đưa `main` vào #145–#149
- **Initial state:** #141, #142 vừa merge; #145–#149 có conflict với `main`.
- **AI action:** Claude Code, prompt P05.
- **AI output:** merge `main` vào 5 nhánh; giải conflict `Program.cs` (đăng ký DI) và 5 file AI-Usage, giữ cả 2 phía; `dotnet format` sắp lại `using`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** merge commit trên `feat/88-users-api`, `feat/90-staff-speakers-api`, `feat/121-account-activation`, `feat/91-attendance-api`, `feat/92-xml-import-export`.
- **Verification:** mỗi nhánh format sạch, build 0 lỗi, test pass; CI 5 PR xanh.
- **Reflection:** —

### AI-DAO-035 · Sửa #145–#149 theo review vòng 2, merge #145–#148
- **Initial state:** Tuấn review #145–#149: #149 Request changes (`int.Parse` tràn → 500); các PR khác có ý nên sửa/câu hỏi.
- **AI action:** Claude Code, prompt P06–P07, skill `/fix-pr`; hỏi Đạo 2 quy tắc chưa có trong tài liệu.
- **AI output:** #145 sắp `roles` bằng `CASE`; #146 `registrationCount` chỉ đếm lượt có chỗ, ghi FR-SP-01, FR-OR-04; #147 dời comment; #148 khóa `UPDLOCK` trong transaction cho check-in/chốt, truyền mã lỗi, test `Completed`; #149 XSD kiểu `Id`, hash ngoài transaction, kiểm tra trùng mã 1 query, Waitlisted → Confirmed khi còn chỗ, rồi sửa thành 2 lượt.
- **Human evaluation:** Đạo chốt: tự chuyển Confirmed (#149), chỉ đếm lượt có chỗ (#146). Tuấn approve #145–#148; Tuấn chạy thử #148 trên SQL Server 2022 (10 check-in song song → 1 lịch sử). Tuấn phát hiện lỗi chiếm chỗ ở bản đầu của việc tự chuyển Confirmed.
- **Decision:** Modified (#149 đổi sang 2 lượt theo review của Tuấn).
- **Implementation:** merge #145 `4f76929`, #146 `41b245d`, #147 `fee7913`, #148 `fb0de5f`; #149 commit `52d2125`, `12bbd19`, `528ef6e`, `1f632d4`, sửa 2 lượt sau đó.
- **Verification:** test id vượt `int` đỏ trên XSD cũ, xanh sau khi sửa; nhập 200 email mới 37,7 s → 1,9 s (máy 20 CPU, InMemory); #149 317/317 test.
- **Reflection:** —

### AI-DAO-036 · Review #143, #150, #151 của Tuấn
- **Initial state:** Tuấn cập nhật #143 sau review AI-DAO-027, mở #150 (API phiên) và #151 (Postman cổng 5111).
- **AI action:** Claude Code, skill `/review-pr`, prompt P06, P08–P10.
- **AI output:** #143: xác nhận 4 ý đã sửa, 1 nit (`ProducesResponseType<FileContentResult>`), vòng 2 xác nhận đã sửa. #150: nên sửa tạo phiên song song trùng giờ (BR-19), nit content type, câu hỏi đổi giờ phiên đã có người đăng ký; vòng 2 xác nhận đã sửa. #151: nit cổng 8080; vòng 2 nên sửa `sevent-venues` còn cổng 5000.
- **Human evaluation:** Đạo yêu cầu review #143; hỏi lại câu hỏi ở #150 có nhầm PR không; yêu cầu chuyển câu hỏi thành thread ở `UpdateAsync`. Đạo tự bấm Approve #143.
- **Decision:** Modified (câu hỏi #150 chuyển từ thân review sang thread theo yêu cầu của Đạo).
- **Implementation:** review trên #143, #150, #151; thread #150 `discussion_r4875076880`.
- **Verification:** gộp từng PR với `main`: format sạch, build 0 lỗi, 238/238 test. Câu SQL `UPDLOCK` chỉ xem bằng `ToQueryString()`, không chạy SQL Server.
- **Reflection:** —

### AI-DAO-037 · Xử lý gợi ý còn mở của Tuấn (#152, #154)
- **Initial state:** #145–#147 đã merge, còn 3 gợi ý/câu hỏi của Tuấn chưa làm.
- **AI action:** Claude Code, prompt P11.
- **AI output:** #152: `RoleOrdering.InDisplayOrder()` dùng chung cho token, `/auth/me`, #4 (bỏ `CASE`), dời comment BR-01, sửa summary `CategoryDto`; issue #153 và #154: `Common/Codes/CodeGenerator` dùng chung cho mã đăng ký, mã kích hoạt, seed.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ Tuấn review; #154 đổi phần dùng chung).
- **Implementation:** PR #152 (`refactor/88-review-followups`), PR #154 (`refactor/153-code-generator`), issue #153.
- **Verification:** #152 299/299 test, #154 298/298 test, CI xanh.
- **Reflection:** —

### AI-DAO-038 · Ghi AI-Usage
- **Initial state:** AI-DAO-034…037 chưa ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P12.
- **AI output:** dòng P05–P12 và các mục của AI-DAO-034…038.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** PR chỉ `AI-Usage/` (`docs/103-ai-usage-dao-review-round2`).
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 11/12/2026 – Đạo (Claude Code)

### AI-DAO-039 · Review lại #151 của Tuấn
- **Initial state:** #151 (Postman cổng 5111) đã review 4 vòng, không còn điểm phải sửa; `main` có thêm #150, #152, #154, #156.
- **AI action:** Claude Code, skill `/review-pr`, prompt P01–P02.
- **AI output:** gộp thử `pr-151` với `main` (`git merge-tree`): không conflict, 12 collection (kể cả `sevent-sessions` mới) dùng `baseUrl` 5111, JSON hợp lệ, không còn `localhost:5000`; 1 nit: cổng `docker compose` là `${API_PORT:-8080}`.
- **Human evaluation:** Đạo chọn Approve thay vì Comment.
- **Decision:** Accepted.
- **Implementation:** review Approve trên #151 (kèm nit ở `sevent-categories.postman_collection.json:4`).
- **Verification:** CI #151 xanh; kiểm tra trên cây gộp với `main`.
- **Reflection:** —

### AI-DAO-040 · Postman đủ endpoint (#99)
- **Initial state:** 12 collection phủ #4–#56; chưa có Auth; mỗi collection tự giữ biến token rỗng, phải dán token tay.
- **AI action:** Claude Code, prompt P02.
- **AI output:** `sevent-auth` (#1 đăng ký, kích hoạt tài khoản tạo sẵn; #2 đăng nhập 7 role seed demo, script lưu token vào environment; #3; #3a), `sevent-local.postman_environment.json` (baseUrl, demoPassword rỗng, token), `doc/postman/README.md` (bảng collection ↔ endpoint, cách chạy), link từ `doc/README.md`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** branch `docs/99-postman-auth`, Refs #99.
- **Verification:** JSON hợp lệ; mã lỗi kỳ vọng đối chiếu với `AuthService` và test tích hợp Auth có sẵn; `dotnet format`, build `-warnaserror`, 345/345 test. Chưa chạy collection trên API thật.
- **Reflection:** —

### AI-DAO-041 · Ghi AI-Usage
- **Initial state:** AI-DAO-039, 040 chưa ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P02.
- **AI output:** prompt log 11/12 và các mục AI-DAO-039…041.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** commit `docs(ai)` trong PR #99.
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 11/12/2026 – Đạo (Claude Code), phần #94

### AI-DAO-042 · Endpoint `/health` (#94)
- **Initial state:** `plan.md` cần gọi `/health` sau deploy nhưng API chưa có.
- **AI action:** Claude Code, prompt P04–P05.
- **AI output:** `Common/Health/DatabaseHealthCheck.cs` (`CanConnectAsync`, không lộ chi tiết lỗi), `MapHealthChecks("/health")` Public, 2 test, ghi chú trong `api-contract.md` (ngoài `/api`, không có số `#`).
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** branch `feat/94-health-endpoint`, Refs #94; sửa `Program.cs` (dùng chung) nên cần Tuấn approve.
- **Verification:** `dotnet format`, build `-warnaserror`, 347/347 test, coverage dòng 95.5%.
- **Reflection:** —

### AI-DAO-043 · Compose cho VPS và hướng dẫn deploy (#94)
- **Initial state:** `compose.yaml` (#120) chạy SQL Server + migration + API cho local; chưa có FE, HTTPS, nền tảng chưa chốt; API dùng `sa`.
- **AI action:** Claude Code, prompt P04–P05; hỏi Đạo chọn nền tảng (VPS + compose, Azure, Render/Railway + SQL ngoài) và đã có hạ tầng chưa.
- **AI output:** `compose.prod.yaml`, `deploy/Caddyfile` (định tuyến `/api`, `/swagger`, `/openapi`, `/health` → API, còn lại → FE), `deploy/db-init.sql` (login `sevent_app` chỉ `db_datareader` + `db_datawriter`), `.env.prod.example`, `doc/deploy.md`; cập nhật `plan.md`, NFR-02, CONTRIBUTING, CLAUDE.md. Đề xuất biến `SEVENT_API_URL` cho FE (FE chưa đọc).
- **Human evaluation:** Đạo chọn VPS + compose, chưa có VPS nên làm phần cấu hình trước.
- **Decision:** Accepted.
- **Implementation:** branch `chore/94-vps-compose`, Refs #94.
- **Verification:** `docker compose -f compose.yaml -f compose.prod.yaml config` hợp lệ, DB và API không mở cổng. Chưa `up` thật, chưa chạy `db-init.sql` trên SQL Server, chưa thử HTTPS.
- **Reflection:** —

### AI-DAO-044 · CD và kiểm tra sau deploy (#96, #97)
- **Initial state:** #159 có compose cho VPS, deploy tay; chưa có CD, chưa tự kiểm tra sau deploy.
- **AI action:** Claude Code, prompt P07.
- **AI output:** `.github/workflows/cd.yml`: sau CI xanh trên `main` build `sevent-api`, `sevent-migrator`, `sevent-fe` lên GHCR (tag SHA + `latest`); nếu có `VPS_HOST` thì SSH (known_hosts cố định, token GHCR qua stdin) chạy `deploy/deploy.sh` (pull, `up -d --no-build`); job `check` gọi `/health` (chờ 2 phút), Swagger, FE. Chọn build trên Actions thay vì trên VPS vì VPS 2 GB RAM đang chạy SQL Server. Trigger `repository_dispatch` `fe-updated` cho repo FE.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** branch `ci/96-cd-deploy` xếp chồng trên `chore/94-vps-compose` (#159), Refs #96, #97.
- **Verification:** `yaml.safe_load` được, `docker compose config` hợp lệ (image GHCR), `bash -n`. Chưa chạy workflow, chưa có VPS; actionlint bị chặn cài.
- **Reflection:** —

### AI-DAO-045 · Sao lưu DB và kiểm tra trước khi nộp (#98)
- **Initial state:** #159, #160 có deploy và CD; chưa có sao lưu DB, chưa có checklist demo trên URL thật.
- **AI action:** Claude Code, prompt P08.
- **AI output:** `deploy/backup-db.sh` (`BACKUP ... WITH CHECKSUM`, `RESTORE VERIFYONLY`, chép ra `backups/`, giữ 14 bản), `deploy/restore-db.sh` (xác nhận bằng tên DB, dừng `api`, `RESTORE ... WITH REPLACE`, chạy lại `db-init`), `db-init.sql` thêm `ALTER USER ... WITH LOGIN` cho DB khôi phục từ server khác, `backups/` vào `.gitignore`/`.dockerignore`, `deploy.md` mục 7 (cron, chép bản sao về máy khác) và mục 8 (checklist M3 theo kịch bản end-to-end). AI tự phát hiện thêm: image SQL Server mặc định là bản Developer, không được dùng cho môi trường thật → `MSSQL_PID=Express` trong #159.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** branch `chore/98-db-backup` xếp chồng trên `ci/96-cd-deploy` (#160); commit `MSSQL_PID` trên `chore/94-vps-compose` (#159).
- **Verification:** `bash -n`, `docker compose config` có `MSSQL_PID: Express`. Chưa chạy sao lưu/khôi phục thật.
- **Reflection:** —

### AI-DAO-046 · Chạy thử deploy trên Docker local, sửa `/categories` (#161)
- **Initial state:** #158–#160 và #98 chưa chạy thật; Đạo nhắc máy có Docker (daemon đang tắt, Đạo tự bật).
- **AI action:** Claude Code, prompt P09–P11.
- **AI output:** chạy `compose.yaml` + `compose.prod.yaml` (`SITE_ADDRESS=:80`, `.env` mật khẩu ngẫu nhiên); seed qua `sevent_app`; script gọi 37 GET với 5 role và các thao tác ghi; phát hiện `GET /api/categories` 500 (`Select` vào record rồi mới `OrderBy`, EF Core không dịch được; test InMemory không bắt được); sửa `CategoryRepository` (sắp xếp trước khi `Select`), thêm 2 test dùng provider SQL Server; tạo issue #161.
- **Human evaluation:** Đạo nhắc máy có Docker, bật daemon, đồng ý tạo issue và push.
- **Decision:** Accepted.
- **Implementation:** branch `fix/161-category-list-sqlserver`; mô tả #158–#160 và PR #98 cập nhật kết quả chạy thật.
- **Verification:** compose: đúng thứ tự, SQL Server Express, chỉ mở 80/443; `sevent_app` bị từ chối `CREATE TABLE`; `/health` 200/503/200 khi tắt bật DB; redeploy theo `IMAGE_TAG`; sao lưu/khôi phục giữ đủ dữ liệu; sau khi sửa 0 lỗi 5xx; test mới đỏ với code cũ, 347/347 xanh. Chưa thử: HTTPS của Caddy (cần domain), đăng nhập GHCR trong `deploy.sh`, workflow CD trên GitHub.
- **Reflection:** —

### AI-DAO-047 · Rà và đóng #121
- **Initial state:** #121 còn mở, checklist trống, dù các PR liên quan đã merge.
- **AI action:** Claude Code, prompt P12.
- **AI output:** đối chiếu 5 hướng sửa và 4 chỗ đang cấn với `main` (A1/`user_roles`, bỏ `managed_by_id`, `password_hash` NULL, mã kích hoạt BR-08/BR-54, Staff không tự check-in, claim `role` mảng, Swagger mọi môi trường); đánh dấu checklist kèm số PR, comment bảng đối chiếu, đóng issue.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** issue #121 (sửa mô tả, comment, đóng). Không đổi code.
- **Verification:** `grep` entity, `sevent_schema.sql`, `api-contract.md`, service; Swagger ở `Production` (AI-DAO-046).
- **Reflection:** —

## 13/12/2026 – Đạo (Claude Code)

### AI-DAO-048 · JSON mẫu cho đăng nhập và người dùng hiện tại (#81, làm 11/12)
- **Initial state:** H6 chưa chốt ai viết JSON mẫu; FR-CM-01, FR-CM-05 chưa có mẫu.
- **AI action:** Claude Code, phiên 11/12 (prompt chưa ghi).
- **AI output:** mục "Mẫu JSON" trong FR-CM-01 (#2) và FR-CM-05 (#3); dòng trỏ mẫu ở FR-AD-09, FR-OR-16, FR-OR-17, FR-SP-02, FR-ST-02; `plan.md` ghi H6: BE viết mẫu trong cùng PR với API.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Deferred (chờ review #170).
- **Implementation:** PR #170 (`docs/81-json-samples`).
- **Verification:** phiên 13/12 AI đối chiếu mã lỗi, thông báo, link với code: khớp; còn 13 use case chưa có mẫu nên #170 chỉ `Refs #81`.
- **Reflection:** —

### AI-DAO-049 · Mở PR #170
- **Initial state:** 3 commit chưa push, `main` có thêm 2 commit.
- **AI action:** Claude Code, `/create-pr`, prompt P01–P02.
- **AI output:** rebase, đưa ghi chú BR-04 ở FR-CM-05 về mục API (gộp vào commit `docs(auth)` khi chưa push), mô tả PR.
- **Human evaluation:** Đạo đọc tiêu đề, mô tả, danh sách commit rồi đồng ý push.
- **Decision:** Accepted.
- **Implementation:** PR #170.
- **Verification:** format, build `-warnaserror` 0 lỗi, 345/345 test; CI xanh.
- **Reflection:** —

### AI-DAO-050 · Sửa PR theo review vòng này của Tuấn
- **Initial state:** 7 thread chưa xử lý trên #157, #158, #159, #160, #162, #163; 6 nhánh chậm `main` 2 commit; #159 ← #160 ← #163 xếp chồng.
- **AI action:** Claude Code, `/fix-pr`, prompt P03–P06.
- **AI output:** #157 chỉ đăng nhập Participant lưu `refreshToken` (559abdb); #158 sửa docstring/comment, giữ câu mô tả vì đã chạy thử thấy nó vào log `HealthCheckEnd` (5f1f154); #160 tag FE bằng SHA FE, build đúng SHA, `FE_IMAGE_TAG`, bỏ qua build API khi `fe-updated` nếu image đã có, cách quay lại bản cũ (be42b42); #163 VERIFYONLY trước khi dừng api, `trap ERR` + `set -E` (8e962b6); FE#25, #171 cho 2 câu hỏi; trả lời 7 thread.
- **Human evaluation:** Đạo chọn mở 2 issue, yêu cầu phân tích thêm trước khi sửa, chọn làm đủ theo phân tích, duyệt push; đọc và kiểm chứng diff trước khi push (xác nhận 14/12).
- **Decision:** Modified (đề xuất #158 đổi sau khi Đạo yêu cầu phân tích thêm).
- **Implementation:** commit trên 6 nhánh; issue FE#25, #171.
- **Verification:** CI local 6 nhánh (format, build `-warnaserror`, 345–347 test); `docker compose config` ra đúng tag; mô phỏng `restore-db.sh` lỗi ở VERIFYONLY/RESTORE/db-init; CI GitHub xanh. Chưa chạy `restore-db.sh` trên SQL Server thật, chưa chạy workflow CD.
- **Reflection:** —

### AI-DAO-051 · Review #168, #169
- **Initial state:** 2 PR dọn cấu trúc của Tuấn chưa có review; #169 đổi phần dùng chung, cần Đạo approve.
- **AI action:** Claude Code, `/review-pr`, prompt P06–P07.
- **AI output:** #168: nit thêm test chặn route ngoài `/api`; #169: nên sửa CONTRIBUTING dòng 106 (namespace), hỏi `Repositories/` phẳng; cả 2 hỏi AI-Usage.
- **Human evaluation:** Đạo đọc nháp, yêu cầu Approve cả 2.
- **Decision:** Accepted.
- **Implementation:** review Approve trên #168, #169.
- **Verification:** worktree gộp `main`: format, build, 345/345 test; `merge-tree` #169 với 4 nhánh đang mở không conflict.
- **Reflection:** —

### AI-DAO-052 · Ghi AI-Usage
- **Initial state:** mục của #170 lúc đầu dùng AI-DAO-039/040, trùng ID với các nhánh khác (đã dùng tới 047).
- **AI action:** Claude Code, `/ai-usage`, prompt P07.
- **AI output:** gỡ mục khỏi #170 (87ec78e), ghi lại AI-DAO-048…052 trong PR chỉ `AI-Usage/`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** nhánh `docs/103-ai-usage-dao-1213`.
- **Verification:** quét ID trên mọi nhánh remote; `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

### AI-DAO-053 · Xử lý thread H6 và merge #170
- **Initial state:** #170 CI xanh, mergeable; Tuấn review "Commented", 1 thread ở `doc/plan.md:223` hỏi cặp FE đã đồng ý H6 chưa, nếu có thì ghi người chốt và ngày.
- **AI action:** Claude Code, prompt P08–P09.
- **AI output:** hỏi Đạo thay vì tự đoán; thêm "Chốt: Đạo đề xuất, cặp FE đồng ý; ghi nhận 13/12" vào dòng H6; trả lời và resolve thread; Squash and merge #170, xóa nhánh.
- **Human evaluation:** Đạo xác nhận cặp FE đã đồng ý và yêu cầu merge. Chưa cung cấp tên người FE, ngày chốt thật.
- **Decision:** Accepted.
- **Implementation:** commit `docs(plan): record who settled H6 and when` (3d2b40d) trên `docs/81-json-samples`; #170 merge thành ef9a7a1.
- **Verification:** CI `build`, `pr-lint` xanh trên commit mới trước khi merge. Không chạy CI local (chỉ sửa 1 dòng tài liệu).
- **Reflection:** —

### AI-DAO-054 · Ghi AI-Usage
- **Initial state:** AI-DAO-053 chưa được ghi.
- **AI action:** Claude Code, `/ai-usage`, prompt P10.
- **AI output:** mục AI-DAO-053, 054 trong PR chỉ `AI-Usage/`.
- **Human evaluation:** Đạo đọc và kiểm chứng output của AI trước khi push (xác nhận 14/12).
- **Decision:** Accepted.
- **Implementation:** nhánh `docs/81-ai-usage-dao-1213-merge-170`.
- **Verification:** quét ID trên mọi nhánh remote; `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 17/12/2026 – Đạo (Claude Code)

### AI-DAO-055 · Reflection của Đạo
- **Initial state:** `07-reflection.md` có phần Tuấn (AI-TUAN-030), phần Đạo còn trống; đề (mục III) bắt buộc reflection.
- **AI action:** Claude Code, prompt P01–P02.
- **AI output:** nháp phần Đạo (việc dùng AI, AI giúp gì, AI sai ở đâu và cách phát hiện, phần hiểu và bảo vệ được, hạn chế, lần sau), dẫn ID AI-DAO-001…050; ghi chú bản do Claude tổng hợp. AI nêu rõ quy ước "tự viết" và để Đạo đọc trước khi commit.
- **Human evaluation:** Đạo đọc và đồng ý ("ổn rồi").
- **Decision:** Accepted.
- **Implementation:** `AI-Usage/07-reflection.md`, nhánh `docs/103-ai-usage-dao-reflection`.
- **Verification:** mọi nhận định đối chiếu với register, `08-modified-or-rejected-cases.md`, `04-output-evaluation.md`, `git log`; `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —
