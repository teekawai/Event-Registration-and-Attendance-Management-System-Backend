# Output evaluation – Tuấn

Phần của Tuấn, tách khỏi [`04-output-evaluation.md`](04-output-evaluation.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| ID | Output | Đúng | Sai / thiếu (ai phát hiện) | Rủi ro còn lại |
|---|---|---|---|---|
| AI-TUAN-001 | Kế hoạch các issue | Bám mốc và phân công trong `plan.md`; nêu phụ thuộc #118 | Ngày làm từng việc là AI tự đề xuất | Lệ thuộc #118, #122, #124 chưa merge |
| AI-TUAN-002 | Review #118 | Lỗi tràn số `page` là lỗi thật, trái contract mục 1.5 | AI không chạy code, chỉ đọc lướt phần test | Phần test chưa được đọc kỹ |
| AI-TUAN-003 | Bật plugin | Đúng nguyên nhân (plugin chưa bật) | — | Nhiều skill trùng chức năng với skill của repo |
| AI-TUAN-005 | API sự kiện (#82) | 25 test theo tiêu chí chấp nhận FR-AD-06/07, FR-OR-01/02, FR-PA-02/03 | Test chạy trên EF InMemory, không kiểm tra được câu SQL thật và check constraint. Kiểm tra "là Organiser" dùng `User.Role`, phải sửa khi #124 (nhiều role) merge (AI tự nêu) | Hiệu năng `GET /events` (đếm chỗ theo phiên) trên dữ liệu lớn chưa đo |
| AI-TUAN-014 | Rà việc còn thiếu, đưa API phiên lên PR | Chỉ ra đúng #23–#26 thuộc #82; kiểm tra trên SQL Server thật phủ đủ luồng lỗi FR-OR-03 | Ở P03 AI kết luận "chưa ai làm" vì chỉ xem `main` và remote, bỏ sót nhánh local (AI tự phát hiện ở P04) | 2 request tạo phiên cùng lúc vẫn có thể lọt kiểm tra trùng giờ (đã nêu ở AI-TUAN-011); controller chưa có test HTTP |
