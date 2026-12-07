# Output evaluation

Đánh giá output của AI: đúng/sai ở đâu, ai phát hiện, rủi ro còn lại. Mỗi dòng ứng với 1 ID trong [`01-ai-tool-register.md`](01-ai-tool-register.md).

| ID | Output | Đúng | Sai / thiếu (ai phát hiện) | Rủi ro còn lại |
|---|---|---|---|---|
| AI-DAO-001 | Review #107 (8 comment) | Schema khớp bản cũ; check CI chạy thật; comment có `file:line` và lý do | 2 số dòng lệch diff (AI tự phát hiện trước khi đăng). 2 comment chỉ khen, không có giá trị review (Đạo, AI-DAO-003). Kết luận "bắt buộc tách Repository" bám quy tắc cũ, bị nhóm đổi (AI-DAO-007) | — |
| AI-DAO-002 | Skill `/fix-pr` | Đúng quy trình không force push, tách PR bằng cherry-pick + revert | Chưa chạy thử trên PR thật | Lệnh GraphQL có thể cần chỉnh khi dùng lần đầu |
| AI-DAO-003 | Sửa skill `review-pr` | Bỏ khen, vẫn giữ yêu cầu ≥ 1 nhận xét cụ thể | — | — |
| AI-DAO-004 | Bỏ graphify | Xóa đủ 4 chỗ, không sót tham chiếu | — | Máy ai đã cài hook graphify toàn cục vẫn còn hook (ngoài repo) |
| AI-DAO-005 | CONTRIBUTING v2.0 | Tách quy tắc cứng/mặc định, đồng bộ `CLAUDE.md` + skill | AI không tự đánh giá được việc merge khi chưa ai review; Đạo quyết định | Nhóm chưa đọc trước khi có hiệu lực |
| AI-DAO-006 | Giải thích Squash and merge | Ví dụ đúng với #107 | — | — |
| AI-DAO-007 | Review mới + approve #107 | Đối chiếu từng dòng giải conflict; câu hỏi về transaction là vấn đề thật | Review chạy trong phiên đã viết CONTRIBUTING v2.0, trái yêu cầu "session mới" (AI tự nêu) | Thiên vị khi review tài liệu do chính phiên đó viết |
| AI-DAO-008 | Quy ước API (#117) | 13 mã lỗi gom từ use case; khớp NFR-04/05/07 | Tiêu đề PR dài hơn 72 ký tự (AI tự phát hiện, sửa trước CI). Shape `role` đơn phải đổi thành `roles` sau AI-DAO-012 | FE chưa duyệt |
| AI-DAO-009 | Common H4 (#118) | 29 test, build không cảnh báo | Helper test dispose `content` trước khi gửi (AI tự phát hiện, sửa). CA1822 trên controller test (analyzer báo, đã tắt có lý do) | `DbUpdateException` → 409 chỉ test được với SQL Server thật |
| AI-DAO-010 | Auth (#119) | 16 test theo tiêu chí chấp nhận; refresh token không dùng làm Bearer được | Thời hạn token là đề xuất của AI, BR-03 chưa chốt | Cần đổi sang `roles` (AI-DAO-012); chưa test với SQL Server |
| AI-DAO-011 | Docker (#120) | Compose hợp lệ; publish + migration bundle build được | **Chưa chạy `docker compose up`** (daemon tắt) | Healthcheck/kết nối SQL Server chưa được kiểm chứng |
| AI-DAO-012 | Thiết kế lại role (#121, #122, #124) | 5 chỗ cấn có căn cứ trong tài liệu; giữ đủ 5 role theo đề | Đề xuất ban đầu giữ phạm vi "trong trường" và đưa 3 hướng mà chưa đọc đề gốc (Đạo chỉ ra). Hướng "Organiser đặt mật khẩu" được thay bằng "tài khoản chưa kích hoạt" sau khi Đạo yêu cầu xem lại. Migration do EF sinh xóa cột `role` trước khi chép dữ liệu (AI tự phát hiện, sắp lại) | Kích hoạt bằng Đăng ký không xác minh email; migration chưa chạy trên SQL Server thật |
| AI-DAO-013 | AI-Usage | Đủ 7 mục đề yêu cầu | Bản đầu gộp mục 4, 5 vào timeline, chưa bám sát đề (Đạo yêu cầu làm theo Project objective) | Prompt log ghi lại sau phiên, cần Đạo đối chiếu |
| AI-TUAN-001 | Kế hoạch các issue | Bám mốc và phân công trong `plan.md`; nêu phụ thuộc #118 | Ngày làm từng việc là AI tự đề xuất | Lệ thuộc #118, #122, #124 chưa merge |
| AI-TUAN-002 | Review #118 | Lỗi tràn số `page` là lỗi thật, trái contract mục 1.5 | AI không chạy code, chỉ đọc lướt phần test | Phần test chưa được đọc kỹ |
| AI-TUAN-003 | Bật plugin | Đúng nguyên nhân (plugin chưa bật) | — | Nhiều skill trùng chức năng với skill của repo |
| AI-TUAN-005 | API sự kiện (#82) | 25 test theo tiêu chí chấp nhận FR-AD-06/07, FR-OR-01/02, FR-PA-02/03 | Test chạy trên EF InMemory, không kiểm tra được câu SQL thật và check constraint. Kiểm tra "là Organiser" dùng `User.Role`, phải sửa khi #124 (nhiều role) merge (AI tự nêu) | Hiệu năng `GET /events` (đếm chỗ theo phiên) trên dữ liệu lớn chưa đo |
