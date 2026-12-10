# Prompt log – Tuấn – 07/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/plan` → `bắt đầu lên kế hoạch làm các issues được gắn riêng tên tôi` | Lọc issue chỉ gán cho Tuấn (#82–#86, #100–#104), đọc `plan.md`, lập kế hoạch theo mốc | AI-TUAN-001 |
| <a id="p02"></a>P02 | `đoạn plan đó đâu` | In lại nội dung kế hoạch và đường dẫn file | AI-TUAN-001 |
| <a id="p03"></a>P03 | `/review-pr 118` | Đọc diff #118, đối chiếu quy ước #117, nháp 2 comment, đề xuất Comment | AI-TUAN-002 |
| <a id="p04"></a>P04 | `approve` | Đăng review Approve kèm 2 comment | AI-TUAN-002 |
| <a id="p05"></a>P05 | `load hết skill của dotnet agent kit vào đi` | Tìm plugin đã cài nhưng chưa bật; bật trong `.claude/settings.local.json` | AI-TUAN-003 |
| <a id="p06"></a>P06 | `/reload-plugins`, `/dotnet-agent-kit:spec` (không kèm nội dung) | Hỏi viết spec cho việc nào; Tuấn từ chối câu hỏi | AI-TUAN-004 |
| <a id="p07"></a>P07 | `/contribute issues 82` | Bắt đầu kiểm tra repo; Tuấn dừng giữa chừng | AI-TUAN-005 |
| <a id="p08"></a>P08 | `/contribute các issues chỉ có tên t trong project backend, làm xong thì tạo pr luôn` | Đọc FR/BR #82, tạo nhánh từ nhánh #118, đọc entity/cấu hình | AI-TUAN-005 |
| <a id="p09"></a>P09 | `m đang sửa cái gì đấy` | Báo các thao tác git đã làm, chưa sửa code | AI-TUAN-005 |
| <a id="p10"></a>P10 | `làm tiếp đi` | Viết API sự kiện #16–#22 + test, chạy check như CI, tạo PR | AI-TUAN-005 |
