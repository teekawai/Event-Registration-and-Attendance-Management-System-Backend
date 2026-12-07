<!--
Tiêu đề PR (tiếng Anh, ≤ 72 ký tự, thành commit khi Squash merge):
  <type>(<scope>): <mô tả>     ví dụ: feat(registration): auto-promote waitlist on cancellation (BR-23)
Phần mô tả bên dưới viết tiếng Việt. Có thể xóa các khối hướng dẫn như khối này trước khi gửi.
-->

## Tóm tắt

<!-- 1–3 câu: PR này làm gì và vì sao. -->

Closes #

## Thay đổi chính

-

## Liên quan

- Use case / BR: <!-- FR-xx-nn, BR-xx; hoặc "Không" -->
- PR Frontend: <!-- link, hoặc "Không" -->

## Cách kiểm tra

<!-- Lệnh đã chạy + kết quả (test, coverage). Đính kèm ảnh Swagger/Postman: 1 request thành công + 1 request lỗi. -->

## Checklist

- [ ] Đã chạy local giống CI: `dotnet format --verify-no-changes`, `dotnet build -c Release -warnaserror`, `dotnet test` (kèm coverage)
- [ ] Có test cho BR liên quan, coverage không giảm
- [ ] Đổi API → đã cập nhật `doc/api-contract.md` và báo team Frontend
- [ ] Đổi DB → có đúng 1 migration mới + cập nhật `doc/database/sevent_schema.sql`
- [ ] Endpoint mới có request mẫu trong `doc/postman/`
- [ ] PR < ~400 dòng (không tính migration), mỗi commit 1 mục đích
- [ ] Có dùng AI → đã ghi `AI-Usage/` (register, timeline, prompt log) cho phần việc này
