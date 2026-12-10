# Prompt log – Tuấn – 10/12/2026 – Claude Code (Claude Opus 5.5), phiên 2

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Lược các prompt chỉ bàn cách ghi AI-Usage; đoạn lược trong một prompt đánh dấu `[…]`. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `m check xem còn issues nào t chưa làm gì nữa không(issues của riêng mình t)` | `gh issue list --assignee @me`: 6 issue mở (#81, #82, #86, #102–#104); #82, #86 có PR mở; chỉ ra FR-OR-03 (#23–#26) chưa có trên main | AI-TUAN-014 |
| <a id="p02"></a>P02 | `còn cái j liên quan đến code endpoint không` | Đối chiếu endpoint Tuấn giữ (`plan.md`) với route trong controller: thiếu #23–#26; #53–#56 nằm ở PR #143 | AI-TUAN-014 |
| <a id="p03"></a>P03 | `những cái chưa có code thuộc issues nào, nếu thuộc các issues đang làm rồi thì tại sao lại thiếu, check những cái có lịch sử về promt các thứ ấy` | Đọc mô tả PR #127 và AI-Usage trên main: #23–#26 thuộc #82, #127 ghi "ở PR sau"; kết luận chưa ai làm (sai, xem P04) | AI-TUAN-014 |
| <a id="p04"></a>P04 | `làm nốt các api còn thiếu đi` | Phát hiện nhánh local `feat/82-sessions-api` đã có code (AI-TUAN-011) nhưng chưa push; đổi tên nhánh cũ thành `backup/82-sessions-api-old`, cherry-pick 4 commit lên `main` mới; chạy format, build `-warnaserror`, test 206/206 | AI-TUAN-014 |
| <a id="p05"></a>P05 | `chạy kiểm tra đi, người tạo nhánh  sáng nay là 1 phiên khác […]` | Tìm transcript phiên tạo nhánh (AI-TUAN-011). Chạy compose SQL Server 2022 + seed demo, script gọi #23–#26: 19/19 đúng; so coverage với `main` | AI-TUAN-014 |
| <a id="p06"></a>P06 | `t đã tự đọc code` | Ghi AI-Usage, chuẩn bị PR | AI-TUAN-014 |
