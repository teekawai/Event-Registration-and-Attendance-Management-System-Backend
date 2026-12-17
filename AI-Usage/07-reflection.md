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

**Vai trò của tôi.** Tôi đặt khung làm việc cho cả nhóm và giữ phần lõi của backend. Về quy trình, tôi thiết kế CONTRIBUTING v2.0 (quy tắc cứng/mặc định, quyết định theo mức ảnh hưởng, điều kiện merge) và các skill `review-pr`, `fix-pr`, `ai-usage` mà cả nhóm dùng để review và ghi AI-Usage (AI-DAO-002, 005, 014). Về sản phẩm, tôi làm phần dùng chung (ProblemDetails, mã lỗi, phân trang: AI-DAO-008, 009), xác thực JWT + refresh token + kích hoạt bằng mã (AI-DAO-010, 020, 031), các API người dùng, loại sự kiện, địa điểm, Staff/Speaker, điểm danh, nhập/xuất XML có XSD (AI-DAO-025, 026, 029…033), và toàn bộ đường deploy: Docker, compose, Caddy HTTPS, CD tự deploy khi merge `main`, sao lưu/khôi phục DB (AI-DAO-011, 043…045). Tổng cộng 34 commit trên `main` ngoài AI-Usage, và 15 PR của Tuấn đã merge có review của tôi.

**Cách tôi dùng AI.** Claude Code là người thực thi; tôi giữ quyền quyết định thiết kế, nghiệp vụ và quy trình. Tôi giao việc theo use case và BR trong `doc/srs`, yêu cầu mỗi API có test theo tiêu chí chấp nhận, build `-warnaserror` và coverage trên 90% trước khi đẩy. Tôi đặt các quy tắc đó vào skill để AI của cả nhóm làm cùng một chuẩn, chứ không phụ thuộc vào cách từng người nhắc AI.

**Những lần tôi định hướng lại AI.**
- **Kiến trúc:** AI bám quy tắc cũ "không dùng Repository" và đòi Request changes #107. Tôi đánh giá quy tắc đó không còn phù hợp, giữ Repository, rồi sửa CONTRIBUTING để những tranh luận kiểu này được quyết định theo người bị ảnh hưởng thay vì chặn cả nhóm (AI-DAO-001, 005, 007).
- **Mô hình tài khoản:** AI đưa 3 hướng nhưng giữ phạm vi "trong trường" và để Organiser đặt mật khẩu hộ Staff/Speaker. Tôi đối chiếu với Project objective và chốt nhiều role trên 1 tài khoản, tài khoản chưa kích hoạt do chủ email tự kích hoạt bằng mã. Cách này vừa đủ 5 role theo đề, vừa tránh việc Organiser biết mật khẩu người khác (AI-DAO-012, 020).
- **Kiểm chứng thật:** AI ghi "chưa chạy được vì máy không có Docker". Tôi biết máy có Docker nên yêu cầu bật daemon và chạy cả stack, nhờ đó tìm ra lỗi `/categories` trả 500 chỉ xuất hiện trên SQL Server, trước khi lên VPS (#161, AI-DAO-046).
- **Phân tích rủi ro:** tôi không duyệt bảng xử lý review đầu tiên của AI cho #158, #160, #163 mà yêu cầu phân tích rủi ro từng cách sửa. Kết quả: CD build FE theo SHA cố định và script khôi phục kiểm tra bản sao lưu (VERIFYONLY) trước khi dừng API (AI-DAO-050).
- **Chất lượng review:** tôi bỏ thói quen comment khen của AI và đưa vào skill, để review chỉ chứa góp ý có `file:line` và lý do (AI-DAO-003).

**Quy trình review chéo hoạt động.** Ở nhập XML, AI tự chuyển dòng Waitlisted → Confirmed làm chiếm chỗ của dòng Confirmed bên dưới. Tuấn bắt được lỗi này khi review theo quy trình nhóm; tôi sửa sang xử lý 2 lượt, giữ test cũ và cập nhật FR-OR-14 (AI-DAO-035). Đây là lý do tôi đầu tư vào review có checklist thay vì tin vào CI xanh.

**Đánh đổi tôi chọn.** Merge CONTRIBUTING v2.0 không chờ review để gỡ tranh luận ở #107 kịp M1, sau đó báo nhóm (AI-DAO-005).

**Bài học.** AI làm nhanh và đúng khi tài liệu rõ, nhưng nó bám tài liệu chứ không hiểu bối cảnh. Phần giá trị nhất của tôi là đọc đề gốc, chốt quyết định khi tài liệu lỗi thời, và đòi bằng chứng chạy thật. Lần sau tôi đưa đề gốc cho AI ngay từ đầu, và tự kiểm lại từng quy tắc nghiệp vụ khó (như BR-55) trước khi duyệt.

## Hiển

_(chưa viết)_

## Khải

_(chưa viết)_
