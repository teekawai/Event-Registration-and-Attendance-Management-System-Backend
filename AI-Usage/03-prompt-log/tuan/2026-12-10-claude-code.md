# Prompt log – Tuấn – 10/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `m check xem còn issues nào của mình t mà t chưa làm, nếu cái đó không liên quan gì đến những pr trước thì làm luôn, còn nếu liên quan thì hãy nói với t trước khi hỏi, nói xem nó có ảnh hưởng lớn, khiến dự án lệch hướng nhiều nếu pr trước tệ` | Liệt kê issue mở của Tuấn và PR đang mở; mọi issue chưa làm đều phụ thuộc PR trước; đánh giá mức ảnh hưởng từng issue, không code | AI-TUAN-010 |
| <a id="p02"></a>P02 | `vậy nếu các pr kia xong  và merge vào là được mấy api rồi` | Quét `[Http*]` trên từng nhánh: 19 endpoint của Tuấn + 4 của #119 = 23/57; phát hiện #82 thiếu 4 endpoint phiên (#23–#26) | AI-TUAN-010 |
| <a id="p03"></a>P03 | `à ý là giải quyết được bao nhiêu issues rồi` | Đếm theo `closingIssuesReferences`: merge xong đóng 11/17 issue | AI-TUAN-010 |
| <a id="p04"></a>P04 | `issues 82 t làm chưa nhỉ` | #127 làm 6/7 use case, thiếu FR-OR-03; mô tả #127 đã ghi "phần 1 của #82" | AI-TUAN-010 |
| <a id="p05"></a>P05 | `tại sao chưa làm luôn phần 2 lúc đó` | Suy ra từ mô tả #127: tách vì kích thước PR (+1511 dòng); prompt log không ghi quyết định | AI-TUAN-010 |
| <a id="p06"></a>P06 | `ok làm luôn đi` | Nhánh `feat/82-sessions-api` (từ #127 + merge #136): `SessionService`, `SessionRepository`, `SessionsController`, `PromoteWaitlistAsync(sessionId)`, 25 test, JSON mẫu, Postman | AI-TUAN-011 |
| <a id="p07"></a>P07 | `m có làm cho đúng với cả srs không đấy, t yêu cầu m kh được thay đổi srs để đúng với ý m` | Đối chiếu từng quy tắc với SRS; chỉ ra 1 chỗ AI tự đoán (địa điểm đã xóa → 404) đã ghi vào mục JSON mẫu, hỏi Tuấn chọn 404 hay 400 | AI-TUAN-011 |
| <a id="p08"></a>P08 | `trả 404` | Thêm dòng 2e vào FR-OR-03 ghi Tuấn chốt 10/12 | AI-TUAN-011 |
| <a id="p09"></a>P09 | `m thấy nên làm chung 1 nhánh hay phải tách ra 127 và 136 ấy` | Đề xuất PR riêng cho phiên, đợi #127 và #136 merge rồi mở | AI-TUAN-011 |
| <a id="p10"></a>P10 | `m check xem còn pr nào chưa trả lời đạo nữa không` | Mọi thread đã trả lời; còn 2 yêu cầu trong review body (#127 mô tả PR, #132 đổi base) chưa phản hồi | AI-TUAN-010 |
| <a id="p11"></a>P11 | `comment luôn lên github đi` | Đăng comment trên #127 và #132 | AI-TUAN-010 |
| <a id="p12"></a>P12 | `thế là ok rồi nhỉ, còn các issues còn lại phải phụ thuộc vào các pr chưa được merge kia đúng không` | #86 không phụ thuộc PR code, chỉ cần #133 (docs) | AI-TUAN-010 |
| <a id="p13"></a>P13 | `merge luôn, #86 có ảnh hưởng đến các pr khác không` | Giải conflict AI-Usage của #133 với `main`, chờ CI xanh, squash merge; trả lời #86 chỉ có thể conflict ở `Program.cs` | AI-TUAN-010, AI-TUAN-012 |
| <a id="p14"></a>P14 | `ok` | Nhánh `feat/86-reports-api`; đọc `report-spec.md`, FR-AD-08/09, FR-OR-16/17, BR mục 10; hỏi 2 điểm spec để "chốt khi cài đặt #86" | AI-TUAN-012 |
| <a id="p15"></a>P15 | (chọn) XML #56: `Giống CSV (Recommended)` · Drill-down: `6.3 + id + người đăng ký (Recommended)` | Viết `ReportService`, `ReportRepository`, `ReportsController`, 26 test theo ví dụ tính tay; chạy thật trên SQL Server 2022 với `report-example-data.sql`; ghi 2 điểm đã chốt vào `report-spec.md` | AI-TUAN-012 |
| <a id="p16"></a>P16 | `resolve conflict pr 127` | Merge `main` vào #127 (conflict `using` trong `Program.cs`), 99/99 test, push; CI đỏ vì NU1903 (`Microsoft.Bcl.Cryptography` 10.0.2) có sẵn trên `main` | AI-TUAN-010 |
| <a id="p17"></a>P17 | `t báo đạo rồi, để đạo sửa` | Không sửa package | AI-TUAN-010 |
| <a id="p18"></a>P18 | `cái này kh phải do lỗi của pr của mình mà do pr của đạo đúng kh` | Lỗi vào qua #119; lỗ hổng công bố sau khi #119 merge nên không phải bug của Đạo | AI-TUAN-010 |
| <a id="p19"></a>P19 | `thế thì kệ, làm tiếp đi cái đang dang dở vừa nãy đi` | `/create-pr` cho #86: rebase lên `main`, chạy CI local, gọi `/ai-usage` | AI-TUAN-012 |
| <a id="p20"></a>P20 | (chọn) Đọc code: `Đọc cả hai` | Ghi AI-Usage | AI-TUAN-013 |
