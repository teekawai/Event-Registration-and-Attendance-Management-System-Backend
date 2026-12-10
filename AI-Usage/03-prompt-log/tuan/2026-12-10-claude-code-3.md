# Prompt log – Tuấn – 10/12/2026 (phiên 3) – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/review-pr các pr mới của đạo, xem pr cũ của đạo có rep lại cmt của t chưa, nếu có thì review luôn,` | Rà comment trên các PR của Đạo: PR cũ đã trả lời hết; #145–#149 đã trả lời và có commit sửa. Đọc commit sửa, nháp review lại 5 PR | AI-TUAN-015 |
| <a id="p02"></a>P02 | `đồng ý các cmt trên, approve những đề xuất kia luôn(nếu mà các cmt đó đều không yêu cầu đạo sửa)` / `hãy làm theo đề xuất ở 149` / `m chạy test 148 luôn hộ  đạo nhé(vì đạo kh có sql thật)` | Chạy test attendance trên SQL Server 2022 (container tạm, file test tạm không commit) + 2 test đồng thời, đối chứng code trước fix; Approve #145–#148, Comment #149 và gỡ Request changes cũ | AI-TUAN-015 |
| <a id="p03"></a>P03 | `thế 148 là ok chưa sau khi m test xong` | Trả lời #148 merge được, chỉ còn gợi ý về helper seed của test | AI-TUAN-015 |
| <a id="p04"></a>P04 | `/review-pr các cmt mới của đạo trên các pr của đạo` | Đọc fix d24443d (#149), PR mới #152; phát hiện câu hỏi ở #146 chưa được trả lời; nháp review | AI-TUAN-016 |
| <a id="p05"></a>P05 | `đề xuất của m chọn cái nào` | Đề xuất: đăng như nháp, nhắc ở #146, đồng ý thay đổi dùng chung 201a94a (sau khi đọc commit) | AI-TUAN-016 |
| <a id="p06"></a>P06 | `ok` | Approve #149 (kèm xác nhận 201a94a), approve #152 sau khi build xanh, trả lời thread #146 | AI-TUAN-016 |
| <a id="p07"></a>P07 | `chạy test local đi` | Chạy format/build/test như CI ở worktree riêng: #149 317/317, #152 299/299 | AI-TUAN-016 |
| <a id="p08"></a>P08 | `/review-pr pr mới của đạo` | Review #154 (CodeGenerator): grep chỗ gọi cũ, chạy local 318/318, nháp 1 gợi ý về test | AI-TUAN-017 |
| <a id="p09"></a>P09 | `ok` | Approve #154 sau khi build xanh | AI-TUAN-017 |
| <a id="p10"></a>P10 | `ghi AI usage` | Hỏi Tuấn đã đọc code PR của Đạo chưa | AI-TUAN-018 |
| <a id="p11"></a>P11 | `t đọc rồi` | Ghi AI-Usage AI-TUAN-015…018 | AI-TUAN-018 |
