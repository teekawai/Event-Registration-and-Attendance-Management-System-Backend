# Trường hợp AI đề xuất bị sửa hoặc từ chối – Tuấn

Phần của Tuấn, tách khỏi [`08-modified-or-rejected-cases.md`](08-modified-or-rejected-cases.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| # | ID | AI đề xuất | Người làm gì | Vì sao | Kết quả |
|---|---|---|---|---|---|
| T1 | AI-TUAN-002 | Kết luận review #118 là Comment (có 1 điểm nên sửa) | **Modified**: Tuấn chọn Approve | Điểm nên sửa không chặn merge; #82 cần Common trước M1 | Approve kèm 2 comment trên #118 |
| T2 | AI-TUAN-004 | Chạy `/spec`: hỏi từng vòng rồi viết file spec trước khi code | **Rejected**: Tuấn bỏ qua, làm thẳng #82 | Use case trong `doc/srs` đã là spec của nhóm | Code theo FR/BR có sẵn |
