# Prompt log – Tuấn – 11/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `m xem còn phần code nào thuộc các issues của t mà cần phải code nữa không` | Rà 4 issue đang mở (#81, #102, #103, #104): test BR bắt buộc đã có; commit e2e của #102 chưa push, branch đang track `origin/main`; FR-OR-16 thiếu dòng trỏ mẫu JSON | AI-TUAN-021 |
| <a id="p02"></a>P02 | `ơ 158 t thấy đạo đã trả lời mấy câu hỏi trong cmt của t đâu nhỉ` | Kiểm tra #158: 2 thread chưa có reply, Đạo chưa push thêm; gợi ý nhắn hoặc tag Đạo | AI-TUAN-022 |
| <a id="p03"></a>P03 | `thế xóa hết approve của 158 và 162 đi, đợi đạo trả lời hết các cmt trong đó rồi tính tiếp` | Dismiss approve của Tuấn ở #158, #162 kèm lý do; giữ nguyên comment | AI-TUAN-022 |
| <a id="p04"></a>P04 | `m check toàn bộ dự án, check xem về cách tổ chức file, sắp xếp các thứ có các chỗ nào đang bị ngu` | Rà cấu trúc thư mục so với CONTRIBUTING mục 3–4: WeatherForecast còn sót, `Services/` 2 kiểu, DTO gom file, CONTRIBUTING mục 3 lệch code, file đặt sai chỗ | AI-TUAN-023 |
| <a id="p05"></a>P05 | `1. xóa hết mấy file đó đi` / `2.phần đó m gom lại vào các folder(chọn folder hợp lý, nếu không có thì tạo folder mới)` / `3. các dto bị gom đó thuộc của ai` / `4. các cái phần sai sai sai này xem do ai làm` / `sao doc thắng code lại phải sửa doc? ` / `làm xong báo cáo t` | Branch xóa WeatherForecast; branch gom 6 service vào thư mục con; thống kê người tạo DTO gom file và các chỗ sai theo git author; nhận đã trích sai câu "doc thắng code" | AI-TUAN-023, 024, 025 |
| <a id="p06"></a>P06 | `các phần của đạo thì nhắc đạo bằng cái gì trên github đi` | Tạo issue #164 gán Đạo (DTO gom file, file sai thư mục, test factory, CONTRIBUTING mục 3) | AI-TUAN-023 |
| <a id="p07"></a>P07 | `có` | Tạo issue #165, #166; đổi tên branch, chạy CI local, nháp mô tả PR, hỏi có ghi AI-Usage không | AI-TUAN-024, 025 |
| <a id="p08"></a>P08 | `tạo các pr của t thôi` | Push, mở PR #168, #169; không ghi AI-Usage | AI-TUAN-024, 025 |
| <a id="p09"></a>P09 | `push đi` | Rebase `test/102-end-to-end-flow` lên `main`, chạy lại CI local, push lên đúng branch (không phải `main`) | AI-TUAN-021 |
