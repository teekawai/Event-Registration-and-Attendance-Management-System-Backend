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
| AI-DAO-015 | Migration `user_roles` (#124) | Chép dữ liệu trước khi xóa cột; `Down` chép ngược | Migration EF tự sinh xóa cột `role` trước khi chép, mất dữ liệu (AI tự phát hiện, sắp lại). Lần chạy test đầu đỏ do AI tự `export Jwt__Key` trong shell (AI tự phát hiện, không phải lỗi code) | Chưa chạy trên SQL Server thật |
| AI-DAO-016 | `ICurrentUser` nhiều role | Đọc mọi claim `role`; test tài khoản 2 role | — | Commit sau khi đã được approve, Tuấn chưa xem |
| AI-DAO-017 | Swagger (#125) | Có test môi trường Production | — | Swagger công khai trên bản deploy (đề yêu cầu); tài liệu API lộ ra ngoài là chấp nhận được |
| AI-DAO-018 | Sửa theo review #117, #118 | Cả 4 góp ý đúng (đối chiếu contract 1.5, BR-03); sửa không đổi contract | Bảng đề xuất đầu tiên chỉ tách CHECK ở lỗi 547, bỏ sót "FK trỏ tới id không tồn tại" và định bỏ qua test; sửa lại sau khi Đạo yêu cầu phân tích sâu (P21) | Phân loại 547 dựa vào thông báo tiếng Anh của SQL Server |
| AI-DAO-019 | Ghi AI-Usage | Đủ 7 file, cùng ID | Lúc đầu skill không được nhận vì đang đứng ở branch chưa có skill (AI tự phát hiện, chuyển sang `main`) | Chờ Đạo xác nhận |
| AI-DAO-020 | Fix-pr vòng 2 | Cả 10 góp ý xử lý theo tài liệu; mã kích hoạt chặn được kịch bản chiếm tài khoản; migration vẫn chép dữ liệu trước khi xóa cột | `--delete-branch` khi merge #118 làm GitHub tự đóng #119 vì base bị xóa (AI tự phát hiện, khôi phục branch, mở lại, đổi base). Commit A4 `dc27a62` push sau khi #122 đã được merge nên không vào `main` (AI tự phát hiện, chuyển sang #130). Lần đầu ghép conflict `Program.cs` git trộn 2 bên, AI viết lại đoạn đó | Migration và compose chưa chạy trên SQL Server; phân loại lỗi 547 dựa vào thông báo tiếng Anh |
| AI-DAO-021 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
| AI-TUAN-007 | Kiểm tra cấu hình attribution | Đọc đúng `attribution` rỗng trong settings local | Nguyên nhân phía desktop chỉ là giả thuyết, chưa kiểm | Bản desktop có thể vẫn thêm footer |
| AI-TUAN-008 | Fix-pr 7 PR theo góp ý của Đạo | Xử lý theo tài liệu (CONTRIBUTING mục 3, BR-05, BR-34); #127 có test và chạy thật trên SQL Server; không force push | Dòng `perl` chèn vào commit #135, #136, #137 bị lưu CRLF, `dotnet format` trên checkout LF báo lỗi (AI tự phát hiện, amend trước khi push). Đề xuất ban đầu cho #133 là thêm câu vào doc, Tuấn yêu cầu không sửa doc | #135/#136 chưa chạy trên SQL Server; #132 chưa có CI tới khi đổi base; mã đăng ký seed vẫn đoán được từ seed cố định |
| AI-TUAN-009 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
