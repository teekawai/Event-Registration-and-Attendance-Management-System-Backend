# Prompt log – Tuấn – 11/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/review-pr các pr mới của đạo, và xem đạo deploy lên đâu, nói cho t biết các pr làm công việc gì` | Liệt kê 6 PR mở của Đạo (#157–#160, #162, #163), tóm tắt từng PR; tìm nền tảng deploy: VPS + `docker compose`, chưa có VPS, chưa đặt biến/secret CD | AI-TUAN-019 |
| <a id="p02"></a>P02 | `/review-pr trên gh chưa` | Kiểm tra: 6 PR chưa có review/comment; CD chưa chạy, chưa có URL deploy | AI-TUAN-019 |
| <a id="p03"></a>P03 | `/review-pr m review hết đi` | Đọc diff 6 PR (#160, #163 chỉ phần riêng của PR xếp chồng), grep các repository khác, nháp comment | AI-TUAN-019 |
| <a id="p04"></a>P04 | `những cái nào cmt thì đăng lên` | Đăng 6 review `COMMENT` bằng tài khoản Tuấn | AI-TUAN-019 |
| <a id="p05"></a>P05 | `ghi đã đọc` | Ghi AI-Usage AI-TUAN-019, 020 | AI-TUAN-020 |
