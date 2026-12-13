# Prompt log – Tuấn – 13/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/review-pr` | Định lấy PR của branch hiện tại; Tuấn từ chối lệnh, dừng | AI-TUAN-026 |
| <a id="p02"></a>P02 | `/review-pr tất cả pr mới của đạo và các pr cũ của đạo t đã review và đạo rep lại, cái nào approve thì báo t, còn cái nào cmt thì m cmt thẳng lên luôn nhé` | Kiểm commit sửa của Đạo ở #157–#160, #162, #163 và review #170; đăng review `COMMENT` trên #157, #159, #170; báo #158, #160, #162, #163 approve được | AI-TUAN-026 |
| <a id="p03"></a>P03 | `157 kh cần ảnh nữa, nếu thế thì sao` | Nếu bỏ yêu cầu ảnh thì #157 approve được; nêu 2 cách báo Đạo | AI-TUAN-026 |
| <a id="p04"></a>P04 | `trả lười` | Trả lời thread #157: bỏ yêu cầu ảnh Postman | AI-TUAN-026 |
| <a id="p05"></a>P05 | `/fix-pr tất cả pr của t` | Gom góp ý review của Đạo trên #168, #169; đề xuất: sửa CONTRIBUTING:106, hỏi nhóm ở #164 về `Repositories/`, mở issue cho test route | AI-TUAN-027 |
| <a id="p06"></a>P06 | `168, theo đều xuất` / `169: đạo gợi ý kh, t quên chưa sắp xếp phần đó` / `AI usage: có ghi Usage` / `4: cái đó chỉ là bỏ file rác thôi mà, cần gì test lại` | Gom `Repositories/` vào thư mục con, sửa CONTRIBUTING mục 3–4, chạy CI local; nháp trả lời | AI-TUAN-027 |
| <a id="p07"></a>P07 | `ok, t đọc code rồi` | Push #169, trả lời thread #168, #169, sửa title/mô tả #169, yêu cầu Đạo review lại; ghi AI-Usage | AI-TUAN-027, 028 |
