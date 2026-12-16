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

## 10/12/2026 – Tuấn (Claude Code)

### AI-TUAN-010 · Rà issue, trả lời review, merge #133, giải conflict #127
- **Initial state:** Tuấn còn 11 issue mở; 7 PR đang chờ review (#127, #132–#137); chưa biết issue nào làm được ngay.
- **AI action:** Claude Code, prompt P01–P05, P10–P13, P16–P18.
- **AI output:** bảng issue và phụ thuộc; đếm endpoint (23/57 sau khi merge) và issue (11/17); phát hiện #82 thiếu FR-OR-03; 2 comment trả lời Đạo (#127, #132); giải conflict AI-Usage của #133 rồi merge; merge `main` vào #127; chẩn đoán CI đỏ do NU1903 (`Microsoft.Bcl.Cryptography` 10.0.2, CVE công bố 10/12) có sẵn trên `main` sau #119.
- **Human evaluation:** Tuấn yêu cầu báo trước khi làm việc phụ thuộc PR cũ (P01); cho đăng comment (P11), merge #133 (P13); không để AI sửa NU1903, giao Đạo (P17).
- **Decision:** Accepted; đề xuất tự mở PR sửa package: Rejected.
- **Implementation:** comment trên #127, #132; #133 squash merge `9772f21` (commit giải conflict `3642242`); #127 commit merge `dc47bb5`.
- **Verification:** #133: CI `build` + `pr-lint` xanh trước khi merge. #127: build `-warnaserror` (tắt NuGetAudit) sạch, 99/99 test; `origin/main` riêng cũng báo NU1903; CI GitHub #127 đỏ đúng lỗi NU1903.
- **Reflection:** —

### AI-TUAN-011 · FR-OR-03 quản lý phiên (#82 phần 2)
- **Initial state:** #127 chỉ làm sự kiện (#16–#22), ghi "quản lý phiên ở PR sau"; Organiser chưa tạo được phiên qua API.
- **AI action:** Claude Code, skill `/contribute`, prompt P06–P09.
- **AI output:** `SessionService`, `SessionRepository`, `SessionsController`, `SessionRequest`; thêm `PromoteWaitlistAsync(sessionId)` vào `IRegistrationService` (BR-20, BR-23); sửa phiên khóa hàng `UPDLOCK` như đăng ký; 22 test service + 3 test quyền; JSON mẫu trong FR-OR-03, Postman.
- **Human evaluation:** Tuấn yêu cầu không sửa SRS theo ý AI (P07); AI chỉ ra mã lỗi địa điểm đã xóa là suy đoán của AI; Tuấn chốt 404 (P08). Tuấn đọc code (P20).
- **Decision:** Accepted.
- **Implementation:** nhánh local `feat/82-sessions-api` (từ #127 + merge #136), commit `865628a`, `60a5ca2`, `ac2606a`, `32b4458`. Chưa push: chờ #127, #136 merge.
- **Verification:** build `-warnaserror` sạch, 139/139 test (InMemory), có 3 tiêu chí chấp nhận của FR-OR-03. **Chưa** chạy trên SQL Server (đường `UPDLOCK` + `Include` chưa thử).
- **Reflection:** —

### AI-TUAN-012 · API báo cáo #53–#56 (#86)
- **Initial state:** `report-spec.md` vừa merge (#133); 2 điểm ghi "chốt khi cài đặt #86": trường drill-down, cấu trúc XML.
- **AI action:** Claude Code, skill `/contribute`, `/create-pr`, prompt P13–P15, P19.
- **AI output:** `ReportService` (8 KPI, gom nhóm, làm tròn `AwayFromZero`, CSV UTF-8 BOM, XML), `ReportRepository`, `ReportsController`; 22 test theo ví dụ tính tay + 4 test quyền/tham số; ghi 2 điểm đã chốt vào `report-spec.md` 4.3, 4.4; JSON mẫu FR-AD-08; Postman.
- **Human evaluation:** Tuấn chọn XML giống CSV và drill-down có người đăng ký (P15); đọc code (P20).
- **Decision:** Accepted.
- **Implementation:** nhánh `feat/86-reports-api`, commit `e2661c3`, `4519db7`.
- **Verification:** 89/89 test, coverage dòng 93.3% (`ReportService` 98.6%, `ReportRepository` 94.5%); stack compose tạm SQL Server 2022 + `report-example-data.sql`: summary, trend, drill-down, CSV, XML, 403 khớp từng ô report-spec mục 7; stack và volume đã xóa. CI GitHub sẽ đỏ vì NU1903 tới khi Đạo sửa.
- **Reflection:** —

### AI-TUAN-013 · Ghi AI-Usage
- **Initial state:** AI-TUAN-010…012 chưa được ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P20.
- **AI output:** các dòng trong file 01–06, 08 và prompt log `tuan/2026-12-10-claude-code.md`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR của #86.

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

## 10/12/2026 – Tuấn (Claude Code, phiên 3)

### AI-TUAN-015 · Review vòng 2 các PR của Đạo (#145–#149)
- **Initial state:** Tuấn đã review #145–#149; Đạo đã trả lời mọi thread và push commit sửa.
- **AI action:** Claude Code, skill `/review-pr`, prompt P01–P03.
- **AI output:** đối chiếu từng commit sửa với comment cũ; nháp review lại 5 PR (gợi ý thứ tự role ở 2 chỗ #145, hỏi mở issue #146, nit comment #147, hỏi bằng chứng SQL Server #148, nên sửa cách tự chuyển Waitlisted → Confirmed #149). Chạy toàn bộ test attendance của #148 trên SQL Server 2022 kèm 2 test đồng thời.
- **Human evaluation:** Tuấn đọc code PR (P11); đồng ý các comment; đặt quy tắc chỉ approve khi comment không yêu cầu Đạo sửa; bảo AI tự chạy SQL Server thay vì hỏi Đạo.
- **Decision:** Modified (AI đề xuất chờ Đạo chạy SQL Server cho #148; Tuấn bảo AI chạy).
- **Implementation:** review trên #145, #146, #147, #148 (Approve), #149 (Comment, gỡ Request changes cũ). File test SQL Server chỉ tạm, không commit.
- **Verification:** #148 trên SQL Server: 22/22 test attendance, 2 test đồng thời qua 5/5 lần; cùng 2 test trên code trước fix (8571199) trượt 3/3. CI xanh cả 5 PR. Lỗi C, W, C, C ở #149 chỉ suy ra từ code, không chạy.
- **Reflection:** —

### AI-TUAN-016 · Review vòng 3: #149, #152, #146
- **Initial state:** Đạo sửa #149 (d24443d), mở #152 cho gợi ý ở #145/#147, chưa trả lời câu hỏi ở #146.
- **AI action:** Claude Code, skill `/review-pr`, prompt P04–P07.
- **AI output:** nháp review #149 (lưu ý không hạ BCrypt work factor cho mã kích hoạt), #152 (nit comment enum `Role`), câu nhắc #146; đọc commit dùng chung 201a94a trước khi đề xuất đồng ý.
- **Human evaluation:** Tuấn đọc code PR (P11); hỏi AI chọn phương án nào (P05) rồi đồng ý.
- **Decision:** Accepted.
- **Implementation:** Approve #149 (ghi Tuấn đồng ý 201a94a theo CONTRIBUTING 0.2), Approve #152, trả lời thread #146.
- **Verification:** chạy local như CI ở worktree riêng: #149 317/317, #152 299/299, format sạch, build 0 cảnh báo. CI xanh trước khi approve #152.
- **Reflection:** —

### AI-TUAN-017 · Review #154
- **Initial state:** Đạo mở #154 tách `CodeGenerator` ra `Common/` (đổi phần module của Tuấn).
- **AI action:** Claude Code, skill `/review-pr`, prompt P08–P09.
- **AI output:** đối chiếu #153, BR-08, BR-26; grep chỗ gọi cũ; gợi ý thêm test so với bảng chữ viết thẳng.
- **Human evaluation:** Tuấn đọc code PR (P11), đồng ý.
- **Decision:** Accepted.
- **Implementation:** Approve #154 kèm 1 gợi ý ở `RegistrationServiceTests.cs:151`.
- **Verification:** chạy local 318/318, format sạch, build 0 cảnh báo; CI xanh trước khi đăng.
- **Reflection:** —

### AI-TUAN-018 · Ghi AI-Usage
- **Initial state:** AI-TUAN-015…017 chưa ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P10–P11.
- **AI output:** prompt log `tuan/2026-12-10-claude-code-3.md` và các dòng trong file `-tuan`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR chỉ `AI-Usage/` (`docs/103-ai-usage-tuan-review-dao`).
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 11/12/2026 – Tuấn (Claude Code)

### AI-TUAN-019 · Review 6 PR deploy của Đạo
- **Initial state:** Đạo mở #157 (Postman Auth), #158 (`/health`), #159 (compose VPS), #160 (CD), #162 (sửa `/api/categories` 500 trên SQL Server), #163 (backup/restore DB); chưa ai review. Chưa có VPS, CD chưa chạy.
- **AI action:** Claude Code, skill `/review-pr`, prompt P01–P04.
- **AI output:** tóm tắt việc từng PR và nơi deploy; đọc diff, grep các repository khác (chỉ `CategoryRepository` `Select` trước `OrderBy`), nháp comment: #162 câu hỏi về test InMemory; #158 câu hỏi healthcheck container + nit; #159 FE chưa đọc `SEVENT_API_URL`, thiếu `UseForwardedHeaders`, hỏi ai thuê VPS; #160 tag image FE dùng SHA backend; #163 `restore-db.sh` kẹt `SINGLE_USER` khi `RESTORE` lỗi; #157 thiếu ảnh Postman trên API thật + nit `refreshToken`.
- **Human evaluation:** Tuấn đọc code các PR (P05), đồng ý đăng toàn bộ comment (P04).
- **Decision:** Accepted.
- **Implementation:** 6 review `COMMENT` trên #157, #158, #159, #160, #162, #163; không approve, không merge.
- **Verification:** CI (`build`, `pr-lint`) xanh trên cả 6 PR. Không chạy build/test local, không chạy thử compose/CD.
- **Reflection:** —

### AI-TUAN-020 · Ghi AI-Usage
- **Initial state:** AI-TUAN-019 chưa ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P05.
- **AI output:** prompt log `tuan/2026-12-11-claude-code.md` và các dòng trong file `-tuan`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR chỉ `AI-Usage/` (`docs/103-ai-usage-tuan-review-dao-deploy`).
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

## 11/12/2026 – Tuấn (Claude Code, phiên 2)

### AI-TUAN-021 · Rà việc còn lại và push branch e2e
- **Initial state:** 4 issue của Tuấn còn mở (#81, #102, #103, #104). Commit e2e của #102 chỉ ở local.
- **AI action:** Claude Code, prompt P01, P09 (`tuan/2026-12-11-claude-code-2.md`).
- **AI output:** test BR bắt buộc (CONTRIBUTING mục 8) đã có; branch `test/102-end-to-end-flow` đang track `origin/main`, `git push` trơn sẽ đẩy lên `main`; FR-OR-16 thiếu dòng trỏ mẫu JSON.
- **Human evaluation:** Tuấn bảo push (P09).
- **Decision:** Accepted.
- **Implementation:** rebase lên `main`, push `f520e2d` lên `origin/test/102-end-to-end-flow`; chưa mở PR.
- **Verification:** format sạch, build Release 0 lỗi, 346/346 test. AI chỉ đọc tên test khi rà issue, chưa đọc nội dung.
- **Reflection:** —

### AI-TUAN-022 · Gỡ approve #158, #162
- **Initial state:** Tuấn đã approve #158, #162 nhưng Đạo chưa trả lời comment.
- **AI action:** Claude Code, prompt P02–P03.
- **AI output:** xác nhận 2 thread ở #158 chưa có reply; gợi ý nhắn hoặc tag Đạo.
- **Human evaluation:** Tuấn chọn gỡ approve, chờ Đạo trả lời hết.
- **Decision:** Modified.
- **Implementation:** dismiss 2 approve kèm lý do; comment giữ nguyên.
- **Verification:** 2 review ở trạng thái `DISMISSED`.
- **Reflection:** —

### AI-TUAN-023 · Rà cấu trúc thư mục, mở #164
- **Initial state:** chưa ai soát cấu trúc thư mục so với CONTRIBUTING mục 3–4.
- **AI action:** Claude Code, prompt P04–P06.
- **AI output:** danh sách chỗ lệch (WeatherForecast còn sót, `Services/` 2 kiểu, DTO gom file, CONTRIBUTING mục 3 lệch code, file đặt sai thư mục); thống kê người tạo theo git author; issue #164 gán Đạo.
- **Human evaluation:** Tuấn hỏi lại "sao doc thắng code lại phải sửa doc?"; AI nhận đã trích sai CLAUDE.md (câu đó nói về `doc/` với CLAUDE.md) và nêu lý do khác: CONTRIBUTING mục 3 tự mâu thuẫn.
- **Decision:** Accepted.
- **Implementation:** issue #164.
- **Verification:** AI chỉ xem cấu trúc, namespace, số type mỗi file; không đọc logic.
- **Reflection:** —

### AI-TUAN-024 · Xóa WeatherForecast (#165)
- **Initial state:** `WeatherForecastController`, `WeatherForecast.cs`, file `.http` mẫu còn từ template; `GET /WeatherForecast` mở công khai.
- **AI action:** Claude Code, prompt P05, P07–P08.
- **AI output:** commit xóa 3 file; issue #165; PR #168.
- **Human evaluation:** Tuấn đọc code (xác nhận 13/12). Ở P08 Tuấn chỉ cho tạo PR, chưa ghi AI-Usage (ghi ở AI-TUAN-028).
- **Decision:** Accepted.
- **Implementation:** PR #168.
- **Verification:** format sạch, build 0 warning, 345/345 test, CI xanh; Đạo approve.
- **Reflection:** —

### AI-TUAN-025 · Gom service vào thư mục con (#166)
- **Initial state:** 6 cặp service của Tuấn nằm phẳng trong `Services/`, namespace `SEvent.Services`.
- **AI action:** Claude Code, prompt P05, P07–P08.
- **AI output:** `git mv` 6 cặp vào `Certificates/`, `Events/`, `Feedbacks/`, `Registrations/`, `Reports/`, `Sessions/`; sửa namespace, `using`, CONTRIBUTING mục 3; issue #166; PR #169.
- **Human evaluation:** Tuấn đọc code (xác nhận 13/12).
- **Decision:** Accepted.
- **Implementation:** PR #169.
- **Verification:** format sạch, build 0 warning, 345/345 test, coverage 95.5% bằng `main`, CI xanh; Đạo approve (thay đổi dùng chung).
- **Reflection:** —

## 13/12/2026 – Tuấn (Claude Code)

### AI-TUAN-026 · Review lại PR của Đạo
- **Initial state:** Đạo trả lời review 11/12 trên #157–#160, #162, #163 và mở #170 (JSON mẫu auth).
- **AI action:** Claude Code, skill `/review-pr`, prompt P01–P04 (`tuan/2026-12-13-claude-code.md`).
- **AI output:** kiểm commit sửa (559abdb, 5f1f154, be42b42, 8e962b6) và trả lời; review #170 đối chiếu `AuthMessages`, `LoginRequest`, `ProblemDetailsSetup`, `MeResponse`. Đăng `COMMENT`: #157 còn thiếu ảnh Postman, #159 chưa trả lời `UseForwardedHeaders` và quyết định nền tảng deploy, #170 hỏi cặp FE đã đồng ý H6 chưa. Báo #158, #160, #162, #163 approve được.
- **Human evaluation:** Tuấn bỏ yêu cầu ảnh Postman ở #157 (P03).
- **Decision:** Modified.
- **Implementation:** review trên #157, #159, #170; trả lời thread #157. Không approve, không merge.
- **Verification:** CI xanh trên 7 PR. AI không build/test các PR này ở local. Tuấn đọc code các PR: Chưa.
- **Reflection:** —

### AI-TUAN-027 · Xử lý review trên #168, #169
- **Initial state:** Đạo approve #168, #169 kèm 1 nên sửa (CONTRIBUTING:106), 1 câu hỏi (`Repositories/` để phẳng), 1 nit (test route `/api/`), 1 câu hỏi AI-Usage.
- **AI action:** Claude Code, skill `/fix-pr`, prompt P05–P07.
- **AI output:** đề xuất sửa CONTRIBUTING:106, hỏi nhóm ở #164 về `Repositories/`, mở issue cho test route.
- **Human evaluation:** Tuấn chọn gom `Repositories/` ngay trong #169 (quên làm lúc trước) và bỏ test route (chỉ xóa file thừa).
- **Decision:** Modified.
- **Implementation:** `274a7c8` gom 24 file repository vào 12 thư mục con, namespace `SEvent.Repositories.<Nhóm>`, cập nhật CONTRIBUTING mục 3 và `Repositories/README.md`; `59195cd` CONTRIBUTING mục 4 namespace theo thư mục. Trả lời thread #168, #169; sửa title/mô tả #169; yêu cầu Đạo review lại.
- **Verification:** Tuấn đọc code (P07). Format sạch, build `-warnaserror` 0 lỗi, 349/349 test, CI xanh. Chờ Đạo review lại phần `Repositories/`.
- **Reflection:** —

### AI-TUAN-028 · Ghi AI-Usage
- **Initial state:** AI-TUAN-021…027 chưa ghi.
- **AI action:** Claude Code, skill `/ai-usage`, prompt P07; prompt phiên 11/12 lấy từ lịch sử phiên Claude Code.
- **AI output:** prompt log `tuan/2026-12-11-claude-code-2.md`, `tuan/2026-12-13-claude-code.md` và các dòng trong file `-tuan`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR chỉ `AI-Usage/` (`docs/103-ai-usage-tuan-structure`).
- **Verification:** `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —

### AI-TUAN-029 · `/fix-pr` cho các PR của Tuấn
- **Initial state:** #168, #169 đã được Đạo approve, còn 2 thread chưa resolve.
- **AI action:** Claude Code, skill `/fix-pr`, prompt P01.
- **AI output:** Báo không còn việc phải sửa: CI xanh, merge được, thread đã có trả lời, chờ Đạo resolve; 3 commit mới trên `main` chỉ đổi docs.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** Không đổi code, không push.
- **Verification:** `gh pr checks`, `gh pr view` (mergeable `CLEAN`).
- **Reflection:** —


## 16/12/2026 – Tuấn (Claude Code)

### AI-TUAN-031 · Review lại các PR của Đạo
- **Initial state:** Tuấn đã đăng review ở #192 và #187 lúc 11:12 (phiên khác). Đạo sau đó trả lời thread và push thêm commit lên #187; #186, #188–#190 đã approve.
- **AI action:** Claude Code, skill `/review-pr`, prompt P01–P03 (P02 bị Tuấn từ chối).
- **AI output:** Bảng PR theo trạng thái. #192 chưa có động tĩnh mới, thread `StaffingService.cs:155` (lỗ hổng #191) vẫn mở. #187: 3 thread đã sửa; soạn 2 comment gợi ý (`ForwardLimit` của `X-Forwarded-For`, nhắc trả `AUTH_PERMIT_LIMIT` về 20 sau demo), đề xuất kết luận `COMMENT`.
- **Human evaluation:** Chưa. Tuấn chưa trả lời có đăng, đổi sang `APPROVE` hay sửa nội dung.
- **Decision:** Deferred.
- **Implementation:** Không đăng review, không đổi code.
- **Verification:** `gh pr view`, `gh pr checks`, `gh pr diff`, `gh api` (comment). Không chạy `dotnet test` trong worktree, không kiểm tra cách FE #68 xử lý `X-Forwarded-For`.
- **Reflection:** —

### AI-TUAN-032 · `/fix-pr` cho #199 và #201
- **Initial state:** #199 bị Đạo Request changes: thread bắt buộc sửa race `EventService.cs:256` (BR-29, BR-27), thread nit về dữ liệu cũ, và 2 ý ngoài diff (cặp commit `Revert`, thiếu `AI-Usage`). #201 có 1 nit về KPI. Cả hai nhánh còn commit local chưa push và thiếu 6 commit mới của `main`.
- **AI action:** Claude Code, skill `/fix-pr`, prompt P04–P06.
- **AI output:** Bảng triage; merge `origin/main` vào hai nhánh; nhận ra `e150d38` (#201) và `1432a85` (#199: `UPDLOCK` + transaction + test SQL Server) đã có sẵn từ trước nên không viết lại; chạy format/build/test; sau khi Tuấn đồng ý thì push, sửa mô tả #199, trả lời 3 thread, 1 comment chung, thêm Đạo vào reviewer.
- **Human evaluation:** Tuấn trả lời 3 câu: chấp nhận dữ liệu cũ (không viết script), #199 có dùng AI, cho phép chuyển nhánh; sau đó đồng ý push và nói đã đọc code.
- **Decision:** Accepted.
- **Implementation:** push `91b73fa` lên `fix/198-auto-absent-on-complete` (#199) và `46b5082` lên `docs/200-reschedule-overlap-tradeoff` (#201); mô tả #199 thêm khóa chống race, dữ liệu cũ, số test; reply thread `4947529898`, `4947529910`, `4947530329`.
- **Verification:** `dotnet format --verify-no-changes` (phần kết quả cuối bị cắt khỏi output, build ngay sau đó vẫn chạy), `dotnet build -c Release -warnaserror` 0 warning, `dotnet test` 371 passed, 2 skipped. Test concurrency `EventCompleteConcurrencySqlServerTests` bị skip vì chưa đặt `SEVENT_TEST_SQLSERVER`, CI cũng không chạy nên khóa `UPDLOCK` chưa được chứng minh trên SQL Server thật. CI của 2 PR còn `pending` lúc kết thúc phiên. Chờ Đạo review lại.
- **Reflection:** —

### AI-TUAN-033 · Ghi AI-Usage
- **Initial state:** AI-TUAN-031, 032 chưa được ghi.
- **AI action:** Claude Code, `/ai-usage`, prompt P06.
- **AI output:** prompt log `tuan/2026-12-16-claude-code.md` và các dòng trong file `-tuan`.
- **Human evaluation:** Chưa.
- **Decision:** Accepted.
- **Implementation:** PR chỉ `AI-Usage/` (`docs/103-ai-usage-tuan-fix-pr-199-201`).
- **Verification:** quét ID trên mọi nhánh remote; `grep` không có dữ liệu nhạy cảm; CI.
- **Reflection:** —
