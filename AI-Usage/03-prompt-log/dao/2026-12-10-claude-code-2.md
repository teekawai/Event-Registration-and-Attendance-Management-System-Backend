# Prompt log – Đạo – 10/12/2026 – Claude Code (Claude Opus 5.5), phiên 2

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `review pr của tuấn và fix mr của mình nếu cần, approve rồi thì merge` | Review #143, #144 bằng `/review-pr` (gộp với `main`, format/build/test, đối chiếu report-spec, so diff #144 với #132), soạn nháp; xử lý review của Tuấn trên #141, #142 bằng `/fix-pr` (merge `main`, giải conflict `Program.cs`, sửa phiên đang diễn ra, giờ giả trong test, ID prompt log) | AI-DAO-027, 028 |
| <a id="p02"></a>P02 | Trả lời 2 câu hỏi: `Bỏ Draft và Cancelled (Recommended)`, `Đăng và Approve #144` | Đăng review Comment #143, Approve #144; sửa `eventCount` chỉ đếm sự kiện công khai; push #141, #142, trả lời 5 thread, request review lại | AI-DAO-027, 028 |
| <a id="p03"></a>P03 | `còn phần issue nào của tôi thì tạo pr nốt đi` | Liệt kê issue được gán; làm và mở PR: #145 (#88 người dùng), #146 (#90 Staff/Speaker), #147 (#121 kích hoạt tài khoản), #148 (#91 điểm danh), #149 (#92 XML); bỏ qua các issue deploy (#94, #96–#98) vì nền tảng chưa chốt | AI-DAO-029…033 |
| <a id="p04"></a>P04 | Trả lời câu hỏi `attendanceRate` của #43: `0–1 như báo cáo (Recommended)` | Trả `attendanceRate` dạng 0–1, 4 chữ số; sửa tiêu chí FR-ST-05 `92.78` → `0.9278` | AI-DAO-032 |
