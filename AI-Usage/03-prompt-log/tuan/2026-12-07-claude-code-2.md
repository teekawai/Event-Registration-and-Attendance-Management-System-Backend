# Prompt log – Tuấn – 07/12/2026 – Claude Code (Claude Opus 5.5), phiên 2

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `làm tiếp issues tiếp theo mà chỉ được gán tên t và không bị phụ thuộc vào thằng nào, nhớ làm theo workflow, nhớ viết test đầy đủ, chạy test những phần cần, nhớ check xem đúng với luồng usecase trong doc chưa nhé, xem có bị xung đột gì trước khi làm và sau khi làm không, nếu có thì báo` | Lọc issue chỉ gán cho Tuấn, loại #83–#86 (phụ thuộc #82/PR #127) và #100 (đụng `Program.cs`, seed chưa chốt), chọn #101; đọc BR mục 10, FR-AD-08/09, FR-OR-16/17, schema; hỏi 3 điểm chưa rõ | AI-TUAN-006 |
| <a id="p02"></a>P02 | Trả lời 3 câu hỏi: `Theo sự kiện (Recommended)`, `Mọi trạng thái (Recommended)`, `Số thập phân 0–1 (Recommended)` | Viết `report-spec.md`, dữ liệu ví dụ, chạy SQL đối chiếu trên SQL Server, sửa `totalItems` → `totalCount`, chạy build/test, soạn PR | AI-TUAN-006 |
| <a id="p03"></a>P03 | `1. t thấy ok` / `2. t đã đọc, ok rồi` | Ghi AI-Usage, push, tạo PR | AI-TUAN-006 |
