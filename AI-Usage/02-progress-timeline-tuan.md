# AI progress timeline – Tuấn

Phần của Tuấn, tách khỏi [`02-progress-timeline.md`](02-progress-timeline.md) để không xung đột khi nhiều người ghi song song. Cùng mẫu mục VIII; mỗi mục ứng với 1 ID trong [`01-ai-tool-register-tuan.md`](01-ai-tool-register-tuan.md).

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

## 10/12/2026 – Tuấn (Claude Code, phiên 2)

### AI-TUAN-014 · Đưa API phiên lên PR (#82 phần 2)
- **Initial state:** code FR-OR-03 (AI-TUAN-011) nằm ở nhánh local `feat/82-sessions-api` dựng trên nhánh cũ của #127/#136 (trước khi squash), chưa push; trên `main` chưa có #23–#26.
- **AI action:** Claude Code, skill `/contribute`, `/create-pr`, prompt P01–P06.
- **AI output:** danh sách issue và endpoint còn thiếu; cherry-pick 4 commit lên `main` mới (không conflict), nhánh cũ giữ lại là `backup/82-sessions-api-old`; script kiểm tra 19 ca trên SQL Server.
- **Human evaluation:** Tuấn yêu cầu chạy kiểm tra trước khi push (P05); Tuấn tự đọc code (P06).
- **Decision:** Deferred (chờ review).
- **Implementation:** nhánh `feat/82-sessions-api`, commit `c0115e7`, `62ca3e4`, `5e82b77`, `5e90dd0`, issue #82.
- **Verification:** `dotnet format --verify-no-changes` sạch, build `-warnaserror` 0 cảnh báo, test 206/206. Compose SQL Server 2022 + seed NFR-08: 19/19 ca đúng (tăng capacity 12→14 đẩy đúng 2 người chờ qua `UPDLOCK`; 400/401/403/404/409/422 theo FR-OR-03). Coverage dòng 94.41% → 94.08% vì `SessionsController` 0% (test HTTP cần SQL Server). Chưa thử trên Swagger UI.
- **Reflection:** —
