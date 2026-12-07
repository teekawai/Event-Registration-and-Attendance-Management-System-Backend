# Trường hợp AI đề xuất bị sửa hoặc từ chối

Đề yêu cầu báo cáo cuối kỳ có **ít nhất 3** trường hợp. Chọn từ đây, mỗi trường hợp dẫn ID để người đọc tra prompt và bằng chứng.

| # | ID | AI đề xuất | Người làm gì | Vì sao | Kết quả |
|---|---|---|---|---|---|
| 1 | AI-DAO-001 → 007 | Request changes #107: bắt buộc tách lớp Repository và đổi tên `Models/` ra PR riêng, vì trái quy tắc "không dùng Repository" | **Modified**: Đạo (người BE bị ảnh hưởng) đồng ý cấu trúc mới; review đổi thành chỉ chặn vì conflict, rồi approve | Quy tắc cũ do nhóm đặt, không phải chân lý; theo CONTRIBUTING v2.0 quyết định thuộc người bị ảnh hưởng | #107 merge với Repository |
| 2 | AI-DAO-003 | Review luôn kèm comment khen phần làm tốt | **Rejected**: Đạo yêu cầu bỏ | Comment khen không phải bằng chứng peer review có giá trị, làm loãng review | Skill `review-pr` sửa (#110); 2 comment khen trên #107 bị xóa |
| 3 | AI-DAO-005 | Chờ ít nhất 1 người review CONTRIBUTING v2.0 (24h) trước khi merge | **Rejected**: Đạo merge ngay | Cần quy trình linh hoạt để gỡ tranh luận ở #107 trước M1 | #114 merge; ghi nhận cần báo nhóm |
| 4 | AI-DAO-012 | Chọn 1 trong 3 hướng (vai trò theo sự kiện / giữ nguyên / tổ chức + thành viên), giữ phạm vi trong trường | **Modified**: Đạo yêu cầu bám Project objective → AI bỏ hướng "chỉ phân công theo sự kiện" vì đề bắt buộc 5 role | Đề yêu cầu role-based authorisation và demo account cho mọi role | Chọn "nhiều role trên 1 tài khoản" |
| 5 | AI-DAO-012 | Organiser tạo hộ tài khoản Staff/Speaker kèm mật khẩu (như FR-OR-04/05 cũ) | **Modified**: Đạo yêu cầu xem lại → tài khoản chưa kích hoạt, chủ email tự kích hoạt bằng Đăng ký | Không có đổi/quên mật khẩu nên Organiser sẽ biết mật khẩu người khác mãi mãi | A4, BR-07, BR-54 mới (#122) |
| 6 | AI-DAO-012 | Plan giữ phạm vi "đơn vị trong một trường đại học" | **Rejected**: Đạo từ chối plan, đổi sang nền tảng sự kiện thông thường | Phạm vi trong trường không cần thiết với đề | `00-overview` mục 1, 3, A2, A3 sửa (#122) |
| 7 | AI-DAO-013 | AI-Usage gộp output evaluation và human verification vào timeline | **Modified**: Đạo yêu cầu bám Project objective | Đề liệt kê 7 mục riêng | Thư mục đánh số 01–07 theo đề |
| 8 | AI-TUAN-002 | Kết luận review #118 là Comment (có 1 điểm nên sửa) | **Modified**: Tuấn chọn Approve | Điểm nên sửa không chặn merge; #82 cần Common trước M1 | Approve kèm 2 comment trên #118 |
| 9 | AI-TUAN-004 | Chạy `/spec`: hỏi từng vòng rồi viết file spec trước khi code | **Rejected**: Tuấn bỏ qua, làm thẳng #82 | Use case trong `doc/srs` đã là spec của nhóm | Code theo FR/BR có sẵn |
