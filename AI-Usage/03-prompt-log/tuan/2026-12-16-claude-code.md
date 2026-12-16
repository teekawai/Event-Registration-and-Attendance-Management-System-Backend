# Prompt log – Tuấn – 16/12/2026 – Claude Code (Claude Sonnet 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/review-pr các pr chưa approve của đạo` | Liệt kê PR mở của Đạo: #192, #187 chưa approve; đọc diff, CI, comment Tuấn đã đăng trước đó; không đăng review mới, hỏi Tuấn muốn làm gì | AI-TUAN-031 |
| <a id="p02"></a>P02 | `branch 199` | Định chuyển sang nhánh `fix/198-auto-absent-on-complete` và đọc feedback; Tuấn từ chối lệnh, không chạy | AI-TUAN-031 |
| <a id="p03"></a>P03 | `/review-pr các pr của đạo mới cmt` | Tìm PR của Đạo có comment/commit mới sau review: #187 cần review lại, #186, #188–#190 đã approve; soạn 2 comment (nit) và đề xuất `COMMENT`; chưa đăng, chờ Tuấn | AI-TUAN-031 |
| <a id="p04"></a>P04 | `/fix-pr tất cả của t` | Gom feedback của #199 (Request changes) và #201; lập bảng triage, hỏi 3 câu; chưa đổi code | AI-TUAN-032 |
| <a id="p05"></a>P05 | `1 dữ liệu cũ`<br>`2. có AI, `<br>`3. ừ` | Chốt: chấp nhận dữ liệu cũ, #199 có dùng AI, cho chuyển nhánh; merge `origin/main` vào 2 nhánh, chạy format/build/test trên #199, trình commit và reply nháp | AI-TUAN-032 |
| <a id="p06"></a>P06 | `1. ok`<br>`2. t đọc ròi` | Push 2 nhánh, sửa mô tả #199, trả lời 3 thread, comment chung, re-request Đạo, xem CI; chạy `/ai-usage` | AI-TUAN-032, AI-TUAN-033 |
