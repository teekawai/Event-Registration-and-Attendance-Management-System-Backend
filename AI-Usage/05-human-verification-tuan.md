# Human verification record – Tuấn

Phần của Tuấn, tách khỏi [`05-human-verification.md`](05-human-verification.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| ID | Người kiểm chứng | Đã kiểm tra | Kết quả | Bằng chứng | Còn chờ |
|---|---|---|---|---|---|
| AI-TUAN-001 | Tuấn | Đọc kế hoạch | Làm theo bước 0 | Plan cục bộ | — |
| AI-TUAN-002 | Tuấn | Đọc bản nháp review, chọn Approve | Approve | Review trên #118 | — |
| AI-TUAN-003 | Tuấn | Chạy `/reload-plugins` | Skill hiện ra | 81 skill | — |
| AI-TUAN-005 | Tuấn | Đọc hiểu code (13/12) | Đồng ý | 58/58 test, coverage 91.5% | Đạo review; thử trên Swagger với SQL Server thật |
| AI-TUAN-010 | Tuấn | Duyệt đăng comment, merge #133; quyết định giao NU1903 cho Đạo | Đồng ý | P11, P13, P17; #127, #132, #133 | Đạo sửa NU1903 trên `main` |
| AI-TUAN-011 | Tuấn | Đọc code; yêu cầu đối chiếu SRS; chốt 404 cho địa điểm đã xóa | Đồng ý | P07, P08, P20 | Chạy trên SQL Server; Đạo review khi mở PR |
| AI-TUAN-012 | Tuấn | Đọc code; chọn cấu trúc XML và trường drill-down | Đồng ý | P15, P20; PR của #86 | Đạo review; Khải đối chiếu dashboard FE |
| AI-TUAN-013 | Tuấn | Đọc lại các dòng AI-Usage (13/12) | Đồng ý | PR của #86 | — |
| AI-TUAN-014 | Tuấn | Tự đọc code phiên; yêu cầu chạy kiểm tra trước khi push | Đồng ý tạo PR | P05, P06 | Thử trên Swagger UI; tự review ở phiên mới; Đạo review |
| AI-TUAN-015 | Tuấn | Đọc code PR của Đạo; duyệt comment; đặt quy tắc approve; yêu cầu chạy SQL Server cho #148 | Đồng ý | P02, P11; review trên #145–#149 | — |
| AI-TUAN-016 | Tuấn | Đọc code PR; duyệt comment; đồng ý thay đổi dùng chung 201a94a | Đồng ý | P05, P06, P11; review trên #149, #152 | — |
| AI-TUAN-017 | Tuấn | Đọc code PR; duyệt comment | Đồng ý | P09, P11; review trên #154 | — |
| AI-TUAN-018 | Tuấn | Đọc lại các dòng AI-Usage (13/12) | Đồng ý | PR này | — |
| AI-TUAN-019 | Tuấn | Đọc code PR; duyệt comment trước khi đăng | Đồng ý | P04, P05; review trên #157–#160, #162, #163 | Chạy thử deploy khi có VPS |
| AI-TUAN-020 | Tuấn | Đọc lại các dòng AI-Usage (13/12) | Đồng ý | PR này | — |
| AI-TUAN-021 | Tuấn | Đọc code branch `test/102-end-to-end-flow` (13/12) | Đồng ý | `f520e2d` | Mở PR cho #102 |
| AI-TUAN-022 | Tuấn | Quyết định gỡ approve | Đồng ý | P03; review `DISMISSED` trên #158, #162 | — |
| AI-TUAN-023 | Tuấn | Đọc báo cáo rà soát, hỏi lại lập luận "doc thắng code" | Phát hiện AI trích sai | P05; issue #164 | Đạo xử lý #164 |
| AI-TUAN-024 | Tuấn, Đạo | Tuấn đọc code; Đạo review | Đạo approve | P07 (13/12); PR #168 | — |
| AI-TUAN-025 | Tuấn, Đạo | Tuấn đọc code; Đạo review | Đạo approve | P07 (13/12); PR #169 | — |
| AI-TUAN-026 | Tuấn | Duyệt kết luận, bỏ yêu cầu ảnh #157; đọc code các PR của Đạo (13/12) | Đồng ý đăng | P02–P04; review trên #157, #159, #170 | — |
| AI-TUAN-027 | Tuấn | Đọc code `274a7c8`, `59195cd` | Đồng ý push | P07; PR #169 | Đạo review lại phần `Repositories/` |
| AI-TUAN-028 | Tuấn | Đọc lại các dòng AI-Usage (13/12) | Đồng ý | PR này | — |
| AI-TUAN-029 | — | Chưa | — | P01; #168, #169 | — |
| AI-TUAN-030 | Tuấn | Đọc bản nháp reflection, sửa câu về cách kiểm chứng code, yêu cầu ghi vào file | Đồng ý | Tin nhắn 15/12 trong thread; PR này | Chưa đối chiếu lại với Đạo; prompt log phiên 15/12 chưa ghi |
| AI-TUAN-031 | — | Chưa | — | P01–P03 | Tuấn chưa quyết đăng review #187 |
| AI-TUAN-032 | Tuấn | Đọc code #199 (nói "t đọc ròi" ở P06); trả lời 3 câu hỏi triage; đồng ý push | Đồng ý push | P05, P06; push `91b73fa`, `46b5082` | Chưa chạy test concurrency trên SQL Server; chờ CI và Đạo review lại |
| AI-TUAN-033 | — | Chưa | — | P06 | — |
