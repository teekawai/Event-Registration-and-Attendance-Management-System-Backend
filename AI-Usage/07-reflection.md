# Reflection

Mỗi thành viên **tự viết** phần của mình (AI không viết thay). Gợi ý: AI giúp được gì, sai ở đâu, mình phát hiện bằng cách nào, lần sau làm khác gì. Dẫn ID trong `01-ai-tool-register.md`.

## Tuấn

> Bản này do Claude tổng hợp từ AI-Usage và lịch sử session theo yêu cầu của Tuấn; Tuấn đã đọc, sửa đoạn kiểm chứng code và đồng ý đưa vào (AI-TUAN-030). Mọi nhận định dựa trên việc Tuấn đã làm hoặc đã nói, không thêm ngoài bằng chứng.

**Tôi đã dùng AI vào việc gì.** Tôi dùng Claude Code gần như suốt dự án, ở vai người giao việc và người duyệt chứ không tự gõ code. Phần tôi phụ trách là API sự kiện, phiên và báo cáo (AI-TUAN-005, 011, 012), dữ liệu seed, test end-to-end, và review các PR của Đạo (AI-TUAN-015…019, 026). Tôi giao việc theo issue và theo use case trong `doc/srs`, AI viết code và test, tôi đọc rồi quyết định.

**AI giúp được gì.** Nhanh nhất ở việc dựng API kèm test theo tiêu chí chấp nhận (từ 58 test lên 349 test), rà issue còn thiếu, đối chiếu code với SRS, và chạy thử trên SQL Server 2022 để lấy bằng chứng (AI-TUAN-014, 015).

**AI sai hoặc vượt quyền ở đâu, và tôi phát hiện thế nào.**
- AI định sửa SRS cho khớp mã lỗi do nó tự đoán. Tôi không cho sửa, tự chốt trả 404 và yêu cầu ghi rõ là quyết định của tôi (AI-TUAN-011).
- AI định tự mở PR sửa lỗi `NU1903`. Tôi giao lại cho Đạo vì package là phần dùng chung của Đạo (AI-TUAN-010).
- AI đề xuất nhờ Đạo tự chạy test đồng thời trên SQL Server, trong khi Đạo không có môi trường. Tôi bảo AI chạy thay, và bài test trượt trên code trước khi sửa (AI-TUAN-015).
- Ngày 06/12 AI cài thêm `Npgsql` dù đồ án chỉ dùng SQL Server. Tôi hỏi lại và bỏ nó. (ca này chưa có ID trong register)
- AI trích sai quy tắc "doc thắng code" khi rà cấu trúc thư mục, tôi hỏi lại lập luận và phát hiện (AI-TUAN-023).

Cách phát hiện của tôi: hỏi lại khi thấy lạ, đối chiếu SRS và BR, và đòi chạy thật thay vì chỉ tin CI xanh.

**Phần tôi hiểu và bảo vệ được.** Trong phần mình làm, các quyết định nghiệp vụ là của tôi chứ không phải của AI: trả 404 cho địa điểm đã xóa (AI-TUAN-011), cấu trúc XML xuất và trường drill-down của báo cáo (AI-TUAN-012). Với code do AI viết cho phần của mình, tôi đọc code rồi mới cho push, và format, build, test chạy trước khi đẩy. Khi review PR của Đạo, tôi đọc phần code trong PR, đối chiếu xem code có khớp use case và tài liệu trong `doc` không, và yêu cầu chạy test (có lần chạy trên SQL Server thật) trước khi mới comment hoặc approve. Với báo cáo, tôi đối chiếu số trên SQL Server thật với ví dụ tính tay trong `report-spec`.

**Hạn chế trong cách tôi làm.**
- Nhiều chỗ kiểm chứng của tôi chỉ là "đã đọc code". Còn treo: thử Swagger trên SQL Server cho API sự kiện, chạy thử deploy khi có VPS, đối chiếu dashboard FE với API báo cáo.
- Hồ sơ AI-Usage của tôi chưa có các session ngày 03/12, 06/12, 14/12 và 15/12.
- Phần ghi AI-Usage cũng do AI soạn, tôi chỉ đọc lại.

**Lần sau tôi sẽ** ghi AI-Usage ngay trong ngày; tự giải thích được từng công thức báo cáo và từng quy tắc trạng thái trước khi merge; giữ prompt log nguyên văn, không nhờ AI dựng lại prompt; không đưa mật khẩu vào prompt, kể cả mật khẩu demo.

## Đạo

> Bản này do Claude tổng hợp từ AI-Usage và lịch sử git theo yêu cầu của Đạo; Đạo đã đọc và đồng ý đưa vào (AI-DAO-055). Mọi nhận định dựa trên việc Đạo đã làm hoặc đã nói, không thêm ngoài bằng chứng.

**Tôi đã dùng AI vào việc gì.** Tôi dùng Claude Code suốt dự án ở vai người giao việc, người quyết định và người duyệt. Phần tôi phụ trách là quy trình nhóm (CONTRIBUTING v2.0, các skill `review-pr`, `fix-pr`, `ai-usage`: AI-DAO-002, 005, 014), phần dùng chung và xác thực (AI-DAO-008…010), các API người dùng, loại sự kiện, địa điểm, Staff/Speaker, điểm danh, nhập/xuất XML (AI-DAO-025, 026, 029…033), deploy lên VPS (AI-DAO-011, 043…046), và review các PR của Tuấn (AI-DAO-001, 007, 022, 027, 036, 039, 051).

**AI giúp được gì.** Viết API kèm test theo tiêu chí chấp nhận trong use case và giữ build `-warnaserror`, coverage trên 90%. Rà code so với SRS và BR khi review, gộp thử từng PR với `main` để phát hiện conflict và lỗi `NU1903` trước khi CI báo (AI-DAO-022). Dựng compose, CD, script sao lưu/khôi phục cho phần deploy.

**AI sai hoặc đi chệch ở đâu, và tôi phát hiện thế nào.**
- AI bám cứng quy tắc "không dùng Repository" đang ghi trong tài liệu và đòi Request changes #107. Tôi quyết định giữ Repository vì quy tắc do nhóm đặt chứ không phải chân lý, rồi đổi CONTRIBUTING sang "quyết định theo mức ảnh hưởng" (AI-DAO-001, 005, 007).
- Review của AI luôn kèm comment khen. Tôi bỏ vì không có giá trị review, sửa luôn skill (AI-DAO-003).
- Khi thiết kế lại tài khoản/role, AI đưa 3 hướng mà chưa đọc đề gốc, giữ phạm vi "trong trường" và để Organiser đặt mật khẩu hộ Staff/Speaker. Tôi yêu cầu bám Project objective và xem lại: đổi sang nền tảng sự kiện thông thường, nhiều role trên 1 tài khoản, tài khoản chưa kích hoạt do chủ email tự kích hoạt (AI-DAO-012).
- AI ghi "chưa chạy thật vì máy không có Docker" trong khi máy có Docker, chỉ là daemon đang tắt. Tôi chỉ ra và bắt chạy thật, nhờ đó tìm ra lỗi `/categories` trả 500 trên SQL Server (#161, AI-DAO-046).
- Bảng xử lý review của AI cho #158, #160, #163 còn chung chung. Tôi không duyệt ngay mà yêu cầu phân tích rủi ro từng cách sửa, sau đó cách sửa #158 đổi và #160, #163 được làm kỹ hơn (AI-DAO-050).
- Lỗi tôi không tự bắt được: khi nhập XML, AI tự chuyển dòng Waitlisted → Confirmed làm chiếm chỗ của dòng Confirmed bên dưới, lại sửa test cũ cho khớp. Tuấn phát hiện khi review (AI-DAO-035).

Cách phát hiện của tôi: đối chiếu với Project objective và SRS, hỏi lại khi AI nêu lý do mà tôi biết là sai, và đòi chạy thật thay vì tin "chưa chạy được".

**Phần tôi hiểu và bảo vệ được.** Các quyết định về quy trình và mô hình tài khoản là của tôi: giữ Repository, quyết định theo mức ảnh hưởng, nhiều role trên 1 tài khoản, kích hoạt bằng mã (AI-DAO-020). Với code AI viết, format, build và test được chạy trước khi đẩy; với review, tôi đọc bản nháp trước khi đăng và tự chọn Approve hay Comment (AI-DAO-027).

**Hạn chế trong cách tôi làm.**
- Tôi để AI tự merge PR chỉ sửa `AI-Usage/` mà không đọc trước, chỉ đọc và kiểm chứng sau (xác nhận 14/12, AI-DAO-019). Phần ghi AI-Usage cũng do AI soạn.
- Tôi merge CONTRIBUTING v2.0 ngay, không chờ review, và cần báo nhóm sau đó (AI-DAO-005).
- Còn chưa kiểm chứng: Up/Down migration `user_roles` trên SQL Server (AI-DAO-020), chạy collection Postman trên API thật (AI-DAO-040).
- Hồ sơ AI-Usage của tôi chưa có các việc từ 14/12 đến 16/12 (deploy #159, #160, #163; các bản sửa #186–#192).

**Lần sau tôi sẽ** đưa đề gốc cho AI đọc trước khi bàn phạm vi hay thiết kế; kiểm tra lại lý do AI nêu khi nó nói "không chạy được"; tự hiểu từng quy tắc nghiệp vụ (như BR-55 khi nhập XML) trước khi duyệt code AI viết; ghi AI-Usage ngay trong ngày.

## Hiển

_(chưa viết)_

## Khải

_(chưa viết)_
