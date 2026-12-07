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
- **Human evaluation:** Đạo cần đọc lại, đặc biệt prompt log và phần reflection (AI không viết reflection thay người).
- **Decision:** Deferred – chờ Đạo đọc lại.
- **Implementation:** PR `docs(ai)` này.
- **Verification:** prompt log đối chiếu với lịch sử phiên; không chứa email, mật khẩu, khóa.
- **Reflection:** —

## 07/12/2026 – Tuấn (Claude Code)

### AI-TUAN-001 · Kế hoạch các issue của Tuấn
- **Initial state:** Tuấn có 10 issue gán riêng (#82–#86, #100–#104), chưa có thứ tự làm.
- **AI action:** Claude Code, prompt P01–P02.
- **AI output:** kế hoạch theo mốc M1–M3, chia #82 thành nhiều PR nhỏ; chỉ ra #118 (Common) đang chặn #82.
- **Human evaluation:** Tuấn hỏi lại vị trí plan (P02), sau đó làm theo bước 0 (review #118).
- **Decision:** Accepted.
- **Implementation:** file plan cục bộ, không commit.
- **Verification:** danh sách issue lấy từ `gh issue list --assignee @me`.
- **Reflection:** —

### AI-TUAN-002 · Review PR #118
- **Initial state:** #118 (Common: lỗi, phân trang, user hiện tại) chưa có review, đang chặn #82.
- **AI action:** Claude Code, skill `/review-pr`, prompt P03.
- **AI output:** 1 comment "nên sửa" (tràn số khi `page` lớn → 500 thay vì `[]`), 1 nit (lỗi SQL 547 gồm cả CHECK nhưng trả 409); đề xuất kết luận Comment.
- **Human evaluation:** Tuấn chọn Approve (P04).
- **Decision:** Modified.
- **Implementation:** review trên #118.
- **Verification:** AI đọc diff, đối chiếu mã lỗi/phân trang/ngày giờ với #117; **không** tự chạy build/test, dựa vào CI xanh.
- **Reflection:** —

### AI-TUAN-003 · Bật plugin dotnet-agent-kit
- **Initial state:** plugin đã cài (scope project) nhưng skill không hiện.
- **AI action:** Claude Code, prompt P05.
- **AI output:** tìm ra plugin chưa được bật; thêm `enabledPlugins` vào `.claude/settings.local.json` (gitignore).
- **Human evaluation:** Tuấn chạy `/reload-plugins`, skill hiện ra.
- **Decision:** Accepted.
- **Implementation:** cấu hình máy cá nhân, không commit.
- **Verification:** `/reload-plugins` báo 81 skill.
- **Reflection:** —

### AI-TUAN-004 · `/spec`
- **Initial state:** Tuấn gọi `/dotnet-agent-kit:spec` không kèm nội dung.
- **AI action:** Claude Code, prompt P06.
- **AI output:** câu hỏi chọn việc cần spec và nơi lưu spec.
- **Human evaluation:** Tuấn từ chối câu hỏi, chuyển sang `/contribute` làm thẳng #82.
- **Decision:** Rejected.
- **Implementation:** —
- **Verification:** —
- **Reflection:** —

### AI-TUAN-005 · API sự kiện (#82, phần 1)
- **Initial state:** chưa có controller/service nghiệp vụ; Common nằm ở #118 chưa merge.
- **AI action:** Claude Code, skill `/contribute`, `/create-pr`, prompt P07–P10.
- **AI output:** `EventsController` (#16–#22), `EventService`, `EventRepository`, DTO `Dtos/Events`; test `EventServiceTests` (theo tiêu chí chấp nhận) và `EventsAuthorizationTests`. Nhánh tách từ nhánh của #118.
- **Human evaluation:** Tuấn hỏi AI đang sửa gì (P09), rồi cho làm tiếp (P10). Chưa đọc code.
- **Decision:** Deferred (chờ review).
- **Implementation:** nhánh `feat/82-events-api`, issue #82.
- **Verification:** `dotnet build -c Release -warnaserror` sạch; `dotnet test` 58/58; coverage dòng 91.5% (EventService 96.7%, EventRepository 97.4%). Chưa chạy trên SQL Server thật, chưa thử trên Swagger.
- **Reflection:** —
