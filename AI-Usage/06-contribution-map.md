# Contribution map

Phần nào có AI hỗ trợ, ai chịu trách nhiệm (hiểu và bảo vệ được), đã kiểm chứng thế nào. Mỗi thành viên tự thêm dòng của mình.

| Phần | Người chịu trách nhiệm | Vai trò của AI | Người kiểm chứng | PR / ID |
|---|---|---|---|---|
| Quy trình đóng góp (CONTRIBUTING v2.0, skill `contribute`, `create-pr`, `review-pr`, `fix-pr`) | Đạo | Soạn nội dung theo yêu cầu | Đạo đọc, CI | #109, #110, #114 · AI-DAO-002, 003, 005 |
| Review PR #107 | Đạo | Chạy check, nháp comment | Đạo duyệt từng bản nháp trước khi đăng | #107 · AI-DAO-001, 007 |
| Quy ước API chung (H2) | Đạo, Tuấn | Soạn mục 1 `api-contract.md` | Chờ 1 bạn FE approve | #117 · AI-DAO-008 |
| Common BE (H4) | Đạo | Viết code + test | Test tự động, chờ Tuấn review | #118 · AI-DAO-009 |
| Auth (FR-CM-01, FR-PA-01, FR-CM-05) | Đạo | Viết code + test | Test theo tiêu chí chấp nhận, chờ Tuấn review | #119 · AI-DAO-010 |
| Docker / chạy local | Đạo | Viết Dockerfile, compose | Chưa chạy `compose up` thật | #120 · AI-DAO-011 |
| Thiết kế lại tài khoản/role, phạm vi nền tảng | Đạo (quyết định), cần Tuấn + FE approve | Phân tích, đề xuất, sửa tài liệu | Đối chiếu Project objective | #121, #122 · AI-DAO-012 |
| Thư mục AI-Usage (khung) | Đạo; Tuấn gom cả nhóm (#103) | Dựng khung, ghi phần của Đạo | Đạo đọc lại | AI-DAO-013 |
| DB: bảng `user_roles`, tài khoản chưa kích hoạt | Đạo | Viết entity, migration, schema SQL, ERD | Chờ Tuấn review, chưa chạy SQL Server | #124 · AI-DAO-015 |
| Swagger UI | Đạo | Cấu hình + test | Chờ review | #125 · AI-DAO-017 |
| Đặc tả báo cáo (report-spec, SQL đối chiếu) | Tuấn | Viết spec, dữ liệu ví dụ, chạy SQL đối chiếu | Tuấn đọc, SQL chạy trên SQL Server | #101 · AI-TUAN-006 |
| Bảo trì phụ thuộc (lỗ hổng package) | Đạo | Truy nguồn phụ thuộc, ghim bản vá, chạy CI local | Chờ review #139 | #139 · AI-DAO-023 |
| API danh mục: loại sự kiện, địa điểm (FR-AD-04, FR-AD-05) | Đạo | Viết code, test, JSON mẫu, Postman | Chờ review | #89 · AI-DAO-025 |
| API người dùng, tạo Organiser (#4–#6) | Đạo | Viết controller/service/repository, test, JSON mẫu, Postman | Chờ Tuấn review | #88 · AI-DAO-029 |
| API Staff/Speaker (#27–#32, #34) | Đạo | Viết controller/service/repository, test, tài liệu | Chờ Tuấn review | #146 · AI-DAO-030 |
| Kích hoạt tài khoản (A4) | Đạo | Viết logic kích hoạt, test | Chờ Tuấn review | #147 · AI-DAO-031 |
| API điểm danh (#33, #41–#43) | Đạo | Viết controller/service/repository, test, tài liệu | Chờ Tuấn review | #148 · AI-DAO-032 |
| Nhập/xuất XML, XSD (#50–#52) | Đạo | Viết XSD, service, test XXE, tài liệu | Chờ Tuấn review | #149 · AI-DAO-033 |
| Dọn code sau review (thứ tự role, sinh mã dùng chung) | Đạo | Viết refactor + test | Chờ Tuấn review | #152, #154 · AI-DAO-037 |
| Postman: Auth, environment chung, hướng dẫn chạy (#1–#3a) | Đạo | Viết collection, environment, README | Chờ Tuấn review | #99 · AI-DAO-040 |
| Deploy: `/health`, compose cho VPS, hướng dẫn deploy (#94) | Đạo | Viết health check + test, compose/Caddy/db-init, tài liệu | Chờ Tuấn review; chưa chạy trên VPS | #94 · AI-DAO-042, 043 |
| CD: build image GHCR, deploy VPS, kiểm tra sau deploy (#96, #97) | Đạo | Viết workflow, script deploy, tài liệu | Chưa chạy; chờ VPS | #96, #97 · AI-DAO-044 |
| Sao lưu/khôi phục DB, checklist trước khi nộp (#98) | Đạo | Viết script, tài liệu | Chưa chạy thật | #98 · AI-DAO-045 |
