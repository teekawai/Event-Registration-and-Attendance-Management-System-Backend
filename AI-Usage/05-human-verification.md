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
| AI-DAO-008 | Tuấn | Review #117: đối chiếu mã lỗi + HTTP với mọi use case, giờ UTC với A5, luồng refresh với FR-CM-01/02; 2 góp ý (xử lý ở AI-DAO-018) | Comment | Review trên #117 | 1 bạn FE approve |
| AI-DAO-009 | Tuấn | Review #118: đối chiếu `ErrorCodes`, phân trang, ngày giờ với contract mục 1.3–1.5; tìm ra lỗi tràn số và lỗi phân loại 547 | Approve | Review trên #118 | — |
| AI-DAO-010 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | #119, 45 test local | Tuấn review; thử login trên Swagger/Postman |
| AI-DAO-011 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | #120 | Chạy `docker compose up` thật |
| AI-DAO-012 | Đạo | Đọc phân tích; chỉ ra đề gốc; yêu cầu xem lại xử lý email chưa có tài khoản; đổi phạm vi; duyệt plan | Duyệt plan | Plan, #121, #122, #124 | Tuấn + 1 bạn FE approve #122; chạy migration trên SQL Server |
| AI-DAO-013 | Đạo | Yêu cầu bám Project objective; merge #123 | Merge | #123 | — |
| AI-DAO-014 | Đạo | Merge #123 (có skill `ai-usage`) | Merge | #123 | — |
| AI-DAO-015 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | #124, CI xanh | Tuấn review; chạy migration trên SQL Server |
| AI-DAO-016 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | Commit `ca13e13`, CI xanh | Tuấn xem lại #118 |
| AI-DAO-017 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | #125, CI xanh | Review |
| AI-DAO-018 | Đạo | Yêu cầu phân tích lại, duyệt kế hoạch và nội dung trả lời trước khi push | Push | 4 reply trên #117, #118 | Tuấn review lại |
| AI-DAO-019 | Đạo | Không đọc lại trước khi merge, yêu cầu đẩy luôn (P25); sau đó đọc và kiểm chứng (Đạo xác nhận 14/12) | Merge | PR này | — |
| AI-DAO-020 | Tuấn; Đạo; bạn FE (`TooLeizy`) | Tuấn kiểm tra lại #122 sau khi sửa (BR-08, `pageSize`) và approve; Tuấn approve + merge #117. Đạo chọn phương án bảo mật. Bạn FE merge #122 (trên GitHub không có review chính thức của bạn FE, Đạo cho biết bạn ấy đã approve) | Approve / Merge | #117, #122 | Tuấn review lại #119, #120, #124; chạy migration + compose trên SQL Server |
| AI-DAO-021 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR này | — |
| AI-TUAN-006 | Tuấn | Chọn 3 phương án cho điểm chưa rõ; đọc `report-spec.md` và bảng tính tay; duyệt mô tả PR | Đồng ý | P02, P03; PR của issue #101 | Khải (FE) xác nhận các điểm *(đề xuất)*; đối chiếu với API khi làm #86 |
| AI-TUAN-007 | — | Chưa | — | P01–P02 | Tuấn gửi nơi footer xuất hiện để xác định nguyên nhân |
| AI-TUAN-008 | Tuấn | Đọc hết code thay đổi của 5 PR; chọn cách xử lý từng mục (P04, P06); yêu cầu chạy test và compose trước khi push | Đồng ý push | P04–P10; #127, #132, #135, #136, #137 | Đạo review lại 7 PR và resolve thread |
| AI-TUAN-009 | Tuấn | Đọc lại các dòng AI-Usage (13/12) | Đồng ý | PR này | — |
| AI-DAO-022 | Đạo | Đọc bản nháp review và đồng ý đăng Approve | Đồng ý | Review trên #127, #132, #134–#137 | Đạo tự đọc lại code PR; Tuấn giải conflict `Program.cs` cho #134–#137 và merge |
| AI-DAO-023 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | #139 | Thành viên khác review #139; kiểm tra runtime .NET trên server deploy |
| AI-DAO-024 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #139 | — |
| AI-DAO-025 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR API loại sự kiện | Tuấn review; thử trên Swagger/Postman |
| AI-DAO-026 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR API địa điểm | Tuấn review; thử trên Swagger/Postman |
| AI-DAO-027 | Đạo | Đọc nháp review, chọn kết luận | Đồng ý, đổi #144 sang Approve | Review trên #143, #144 | — |
| AI-DAO-028 | Đạo | Chọn cách đếm `eventCount` | Bỏ `Draft` và `Cancelled` | Thread #141 | Tuấn review lại #141, #142; Đạo bổ sung ảnh Swagger |
| AI-DAO-029 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR API người dùng | Tuấn review; thử trên Swagger/Postman |
| AI-DAO-030 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #146 | Tuấn review; thử trên Swagger/Postman |
| AI-DAO-031 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #147 | Tuấn review |
| AI-DAO-032 | Đạo | Chốt dạng `attendanceRate` | 0–1 như báo cáo | Câu trả lời P04 | Tuấn review #148; báo Hiển đổi hiển thị |
| AI-DAO-033 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #149 | Tuấn review (gồm thay đổi dùng chung); chạy nhập thử trên SQL Server |
| AI-DAO-034 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | Merge commit trên 5 nhánh | — |
| AI-DAO-035 | Đạo; Tuấn | Đạo chốt 2 quy tắc (P07). Tuấn review lại, chạy #148 trên SQL Server 2022 | Approve #145–#148; #149 còn chờ | Review trên #145–#149 | Tuấn review lại #149 |
| AI-DAO-036 | Đạo | Đọc review, yêu cầu chuyển câu hỏi #150 thành thread, tự Approve #143 | #143 merged | Review trên #143, #150, #151 | Tuấn trả lời thread #150 |
| AI-DAO-037 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #152, #154 | Tuấn review (#154 đổi phần dùng chung) |
| AI-DAO-038 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR này | — |
| AI-DAO-039 | Đạo | Đọc nháp review, chọn Approve | #151 approved | Review trên #151 | — |
| AI-DAO-040 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #99 | Chạy collection trên API đã seed (local hoặc URL deploy); Tuấn review |
| AI-DAO-041 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #99 | — |
| AI-DAO-042 | — | Chưa | — | PR `/health` | Tuấn review (`Program.cs` dùng chung) |
| AI-DAO-043 | Đạo | Chọn nền tảng VPS + compose | — | PR compose | `up` trên VPS thật, kiểm tra `/health`, Swagger, HTTPS; báo nhóm và team FE về nền tảng, `SEVENT_API_URL` |
| AI-DAO-044 | — | Chưa | — | PR CD | Cấu hình biến/secret, chạy CD lần đầu sau khi merge, xem log 3 job |
| AI-DAO-045 | — | Chưa | — | PR #98 | Chạy sao lưu + khôi phục thử (local hoặc VPS) trước khi nộp |
| AI-DAO-046 | Đạo | Bật Docker daemon; xem kết quả test | Đồng ý tạo issue #161 và push | Issue #161, PR sửa lỗi | Tuấn review bản sửa (`CategoryRepository` của Đạo) |
| AI-DAO-047 | — | Chưa | — | Comment đóng #121 | Đạo/Tuấn đọc lại comment, mở lại nếu thiếu |
| AI-DAO-048 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR #170 | Tuấn review #170 |
| AI-DAO-049 | Đạo | Đọc tiêu đề, mô tả, commit trước khi push | Đồng ý push | PR #170 | — |
| AI-DAO-050 | Đạo | Chọn hướng cho 2 câu hỏi, yêu cầu phân tích thêm, duyệt push | Đồng ý | Thread trên 6 PR, FE#25, #171 | Tuấn kiểm tra lại các thread; chạy thử restore trên VPS/local |
| AI-DAO-051 | Đạo | Đọc nháp review | Yêu cầu Approve cả 2 | Review trên #168, #169 | — |
| AI-DAO-052 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR này | — |
| AI-DAO-053 | Đạo | Xác nhận cặp FE đã đồng ý H6 | Đồng ý merge | Thread đã resolve trên #170; commit squash ef9a7a1 | Bổ sung tên người FE chốt, ngày chốt hoặc link tin nhắn; Tuấn xem câu trả lời ở thread |
| AI-DAO-054 | Đạo | Đọc và kiểm chứng output của AI trước khi push (Đạo xác nhận 14/12) | Đồng ý | PR này | — |
| AI-DAO-055 | Đạo | Đọc bản nháp reflection trước khi commit | Đồng ý, không sửa | PR này | — |
