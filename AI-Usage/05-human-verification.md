# Human verification record

Việc **người** đã làm để xác nhận output của AI, và việc còn chờ. Kiểm tra tự động (CI, test) chỉ tính là bằng chứng khi người đã xem kết quả. Mỗi dòng ứng với 1 ID trong [`01-ai-tool-register.md`](01-ai-tool-register.md).

| ID | Người kiểm chứng | Đã kiểm tra | Kết quả | Bằng chứng | Còn chờ |
|---|---|---|---|---|---|
| AI-DAO-001 | Đạo | Đọc bản nháp 8 comment trước khi đăng, chọn mức Request changes | Đăng | Review trên #107 | — |
| AI-DAO-002 | Đạo | Đọc nội dung skill, yêu cầu merge | Merge | #109, CI xanh | Dùng thử trên PR thật |
| AI-DAO-003 | Đạo | Yêu cầu bỏ khen, đọc thay đổi | Merge | #110 | — |
| AI-DAO-004 | Đạo | Yêu cầu bỏ graphify, đồng ý merge | Merge | #112, `git grep -i graphify` rỗng | — |
| AI-DAO-005 | Đạo | Đọc CONTRIBUTING v2.0, quyết định merge không chờ review | Merge | #114 | Nhóm đọc và góp ý |
| AI-DAO-007 | Đạo | Quyết định đồng ý cấu trúc Repository/`Models/`; đọc bản nháp review mới; yêu cầu approve sau khi Tuấn sửa | Approve | Review trên #107 | — |
| AI-DAO-008 | Đạo | Chưa | — | #117, CI xanh | 1 bạn FE approve |
| AI-DAO-009 | Đạo | Chưa đọc code | — | #118, CI xanh, 29 test | Tuấn review; Đạo đọc hiểu code trước khi bảo vệ |
| AI-DAO-010 | Đạo | Chưa đọc code | — | #119, 45 test local | Tuấn review; thử login trên Swagger/Postman |
| AI-DAO-011 | Đạo | Chưa | — | #120 | Chạy `docker compose up` thật |
| AI-DAO-012 | Đạo | Đọc phân tích; chỉ ra đề gốc; yêu cầu xem lại xử lý email chưa có tài khoản; đổi phạm vi; duyệt plan | Duyệt plan | Plan, #121, #122, #124 | Tuấn + 1 bạn FE approve #122; chạy migration trên SQL Server |
| AI-DAO-013 | Đạo | Yêu cầu bám Project objective | Đang sửa | #123 | Đạo đối chiếu prompt log |
| AI-TUAN-001 | Tuấn | Đọc kế hoạch | Làm theo bước 0 | Plan cục bộ | — |
| AI-TUAN-002 | Tuấn | Đọc bản nháp review, chọn Approve | Approve | Review trên #118 | — |
| AI-TUAN-003 | Tuấn | Chạy `/reload-plugins` | Skill hiện ra | 81 skill | — |
| AI-TUAN-005 | Tuấn | Chưa đọc code | — | 58/58 test, coverage 91.5% | Tuấn đọc hiểu code; Đạo review; thử trên Swagger với SQL Server thật |
