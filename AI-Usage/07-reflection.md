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

_(chưa viết)_ – Gợi ý các trường hợp đã sửa/từ chối đề xuất của AI: AI-DAO-003, AI-DAO-005, AI-DAO-007, AI-DAO-012.

## Hiển

_(chưa viết)_

## Khải

_(chưa viết)_
