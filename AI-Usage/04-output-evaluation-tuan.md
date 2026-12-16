# Output evaluation – Tuấn

Phần của Tuấn, tách khỏi [`04-output-evaluation.md`](04-output-evaluation.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| ID | Output | Đúng | Sai / thiếu (ai phát hiện) | Rủi ro còn lại |
|---|---|---|---|---|
| AI-TUAN-001 | Kế hoạch các issue | Bám mốc và phân công trong `plan.md`; nêu phụ thuộc #118 | Ngày làm từng việc là AI tự đề xuất | Lệ thuộc #118, #122, #124 chưa merge |
| AI-TUAN-002 | Review #118 | Lỗi tràn số `page` là lỗi thật, trái contract mục 1.5 | AI không chạy code, chỉ đọc lướt phần test | Phần test chưa được đọc kỹ |
| AI-TUAN-003 | Bật plugin | Đúng nguyên nhân (plugin chưa bật) | — | Nhiều skill trùng chức năng với skill của repo |
| AI-TUAN-005 | API sự kiện (#82) | 25 test theo tiêu chí chấp nhận FR-AD-06/07, FR-OR-01/02, FR-PA-02/03 | Test chạy trên EF InMemory, không kiểm tra được câu SQL thật và check constraint. Kiểm tra "là Organiser" dùng `User.Role`, phải sửa khi #124 (nhiều role) merge (AI tự nêu) | Hiệu năng `GET /events` (đếm chỗ theo phiên) trên dữ liệu lớn chưa đo |
| AI-TUAN-010 | Rà issue/PR, trả lời review, merge #133, conflict #127 | Số endpoint/issue lấy từ code và GitHub, không nhớ; tìm đúng nguồn NU1903 bằng cách build riêng `main` | Lệnh `git stash pop` chạy nhầm trong worktree tạm, bị git từ chối, stash còn nguyên (AI tự phát hiện, kiểm tra lại) | CI mọi PR đỏ tới khi `main` sửa NU1903 |
| AI-TUAN-011 | FR-OR-03 quản lý phiên | Bám BR-17…21, BR-23; dùng lại logic đẩy chờ và phạm vi xem #17 thay vì viết lại | AI tự chọn 404 cho địa điểm đã xóa và ghi vào JSON mẫu khi SRS chưa có (Tuấn phát hiện qua P07, chốt lại) | `UPDLOCK` chưa chạy trên SQL Server; 2 request tạo phiên cùng lúc vẫn có thể lọt kiểm tra trùng giờ |
| AI-TUAN-012 | API báo cáo #53–#56 | Số khớp ví dụ tính tay trên cả InMemory và SQL Server; hỏi trước 2 điểm spec để ngỏ | Truy vấn đếm chứng nhận bằng `GroupBy` + `ToDictionaryAsync` không dịch được (AI tự phát hiện qua test); `using` bị chèn 2 lần (AI tự phát hiện qua build). AI tự thêm chặn CSV injection, spec không ghi | Trend gom ngày trong bộ nhớ (có ghi `shortcut:`); PR ~1630 dòng |
| AI-TUAN-013 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
| AI-TUAN-014 | Rà việc còn thiếu, đưa API phiên lên PR | Chỉ ra đúng #23–#26 thuộc #82; kiểm tra trên SQL Server thật phủ đủ luồng lỗi FR-OR-03 | Ở P03 AI kết luận "chưa ai làm" vì chỉ xem `main` và remote, bỏ sót nhánh local (AI tự phát hiện ở P04) | 2 request tạo phiên cùng lúc vẫn có thể lọt kiểm tra trùng giờ (đã nêu ở AI-TUAN-011); controller chưa có test HTTP |
| AI-TUAN-015 | Review vòng 2 #145–#149, test SQL Server #148 | Test đồng thời có đối chứng (trượt trên code trước fix) nên chứng minh được fix; phát hiện cách tự chuyển Waitlisted chiếm chỗ dòng Confirmed (#149) | 2 test đỏ lúc đầu trên SQL Server do helper seed thiếu `CheckInAt`, không phải lỗi code (AI tự phát hiện, ghi thành gợi ý) | Lỗi C, W, C, C chưa chạy để xác nhận (Đạo đã sửa và có test ở vòng sau) |
| AI-TUAN-016 | Review #149, #152, #146 | Đọc commit dùng chung 201a94a trước khi đề xuất đồng ý; chỉ ra rủi ro hạ work factor cho mã kích hoạt 2^40 | — | `Extra` có thể ghi đè key chuẩn (chỉ là gợi ý) |
| AI-TUAN-017 | Review #154 | Grep không còn chỗ gọi cũ; chạy local | — | Test mã vẫn so với chính `CodeGenerator` tới khi Đạo thêm test |
| AI-TUAN-018 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
| AI-TUAN-019 | Review #157–#160, #162, #163 | Comment có `file:line`, lý do và đề xuất sửa; grep xác nhận lỗi `Select` trước `OrderBy` chỉ có ở `CategoryRepository` | — | Không chạy local nên lỗi chỉ lộ khi chạy thật (compose, CD, restore) chưa được kiểm; AI-Usage của Đạo chỉ lướt |
| AI-TUAN-020 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
| AI-TUAN-021 | Rà việc còn lại, push e2e | Phát hiện branch track `origin/main` trước khi push | Chỉ đọc tên test, chưa đọc nội dung (AI tự nêu) | Chưa đối chiếu toàn bộ endpoint với controller |
| AI-TUAN-022 | Gỡ approve #158, #162 | Đúng 2 review, có lý do | — | — |
| AI-TUAN-023 | Rà cấu trúc thư mục, #164 | Liệt kê đúng chỗ lệch, có người tạo theo git author | Trích sai CLAUDE.md "doc thắng code" (Tuấn phát hiện) | Không đọc logic; `Repositories/` để phẳng không được nêu (Đạo phát hiện ở #169) |
| AI-TUAN-024 | Xóa WeatherForecast | Xóa đủ 3 file, không còn tham chiếu | — | — |
| AI-TUAN-025 | Gom service | Chỉ rename + `namespace`/`using`; sửa CONTRIBUTING mục 3 | Bỏ sót dòng namespace ở CONTRIBUTING mục 4 (Đạo phát hiện) | — |
| AI-TUAN-026 | Review lại 7 PR của Đạo | Kiểm từng commit sửa với comment cũ; mẫu #170 đối chiếu với code | Đòi ảnh Postman ở #157 dù Tuấn không cần (Tuấn sửa) | Không chạy local; deploy chưa chạy thật |
| AI-TUAN-027 | Xử lý review #168, #169 | Diff ngoài rename chỉ `using`/`namespace`; 349/349 test | Lần ghi file đầu đổi xuống dòng LF → CRLF (AI tự phát hiện qua `git diff --stat`, sửa trước khi commit) | PR #169 lớn hơn phạm vi #166, chờ Đạo review lại |
| AI-TUAN-028 | Ghi AI-Usage | Đủ các file, cùng ID | — | Không có người xác nhận trước khi merge (theo #129) |
| AI-TUAN-029 | `/fix-pr` #168, #169 | Đúng: 2 PR đã approve, CI xanh, các thread đã có trả lời; 3 commit `main` mới chỉ đổi docs | — | Không kiểm tra từng file trong 8 commit #168 thua `main` |
| AI-TUAN-031 | Review lại PR của Đạo | Đúng: #187 đã xử lý đủ 3 thread; #192 chưa có thay đổi; #186, #188–#190 đã approve | Ở P01 AI chỉ liệt kê PR chưa approve; Tuấn gõ lại yêu cầu ở P03 để lấy PR có comment mới (Tuấn phát hiện) | Chưa chạy code, chưa xem FE #68; review #187 chưa đăng |
| AI-TUAN-032 | `/fix-pr` #199, #201 | Đúng: phát hiện commit sửa race và KPI đã có sẵn, merge `main`, 371 test pass | Test `EventCompleteConcurrencySqlServerTests` bị skip, khóa `UPDLOCK` chưa chạy trên SQL Server thật (AI báo, Tuấn chưa chạy) | Race BR-29 chưa kiểm chứng thực; 2 lần "Hoàn tất" cùng lúc dựa vào đọc lại `Confirmed` sau khi chờ khóa |
| AI-TUAN-033 | Ghi AI-Usage | Đủ các file, cùng ID | — | Chưa có người xác nhận trước khi merge |
