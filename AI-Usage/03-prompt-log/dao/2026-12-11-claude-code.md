# Prompt log – Đạo – 11/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `review với tạo pr tiếp đi` | Tìm PR đang mở (#151 của Tuấn), review lại bằng `/review-pr` (gộp thử với `main` mới, kiểm tra `baseUrl` cả 12 collection, JSON hợp lệ, cổng khớp `launchSettings.json`/`compose.yaml`), soạn nháp 1 nit; hỏi đăng Comment hay Approve và PR tiếp theo làm issue nào | AI-DAO-039 |
| <a id="p02"></a>P02 | `approve luôn, rồi làm #99` | Đăng review Approve #151 kèm nit `API_PORT`; làm #99: so collection với 56 endpoint của contract, thấy thiếu Auth #1–#3a; thêm `sevent-auth` (đăng nhập theo role lưu token vào environment), `sevent-local` environment, `doc/postman/README.md`; chạy CI local; ghi AI-Usage; mở PR | AI-DAO-039, 040, 041 |
