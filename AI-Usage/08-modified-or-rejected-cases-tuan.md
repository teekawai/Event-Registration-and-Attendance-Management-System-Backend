# Trường hợp AI đề xuất bị sửa hoặc từ chối – Tuấn

Phần của Tuấn, tách khỏi [`08-modified-or-rejected-cases.md`](08-modified-or-rejected-cases.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| # | ID | AI đề xuất | Người làm gì | Vì sao | Kết quả |
|---|---|---|---|---|---|
| T1 | AI-TUAN-002 | Kết luận review #118 là Comment (có 1 điểm nên sửa) | **Modified**: Tuấn chọn Approve | Điểm nên sửa không chặn merge; #82 cần Common trước M1 | Approve kèm 2 comment trên #118 |
| T2 | AI-TUAN-004 | Chạy `/spec`: hỏi từng vòng rồi viết file spec trước khi code | **Rejected**: Tuấn bỏ qua, làm thẳng #82 | Use case trong `doc/srs` đã là spec của nhóm | Code theo FR/BR có sẵn |
| T3 | AI-TUAN-010 | AI tự mở PR `fix` thêm `Microsoft.Bcl.Cryptography` 10.0.16 để sửa NU1903 trên `main` | **Rejected**: Tuấn đã báo Đạo, để Đạo sửa | Lỗi vào qua #119 của Đạo, package là phần dùng chung Đạo phụ trách | Không sửa package; #127 chờ `main` xanh |
| T4 | AI-TUAN-011 | Trả `404` khi địa điểm không tồn tại/đã xóa và ghi vào JSON mẫu FR-OR-03 dù SRS chưa có mã lỗi | **Modified**: Tuấn yêu cầu không sửa SRS theo ý AI; AI nêu 2 phương án, Tuấn chốt 404 và ghi rõ là quyết định của Tuấn (dòng 2e) | SRS chỉ ghi "địa điểm chưa xóa", không ghi mã lỗi | FR-OR-03 có dòng 2e "Tuấn chốt 10/12" |
| T5 | AI-TUAN-015 | Kết luận #148 là Comment, nhờ Đạo tự chạy 2 request check-in song song trên SQL Server rồi dán kết quả | **Modified**: Tuấn bảo AI chạy thay vì Đạo không có SQL Server | Cần bằng chứng chạy thật trước khi merge, Đạo không có môi trường | AI chạy trên SQL Server 2022 kèm đối chứng; Approve #148 |
