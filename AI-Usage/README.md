# AI-Usage – SEvent (Nhóm 4)

Hồ sơ sử dụng AI theo mục III của Project objective: mọi lần dùng AI đều được ghi lại và được người kiểm chứng. Báo cáo cuối kỳ lấy ít nhất 3 trường hợp AI đề xuất bị **sửa** hoặc **từ chối** từ file này (cột "Quyết định" = Modified/Rejected).

| File | Nội dung (mục đề yêu cầu) |
|---|---|
| [`tool-register.md`](tool-register.md) | AI tool register: mỗi lần dùng 1 dòng (ID, ngày, người, công cụ, mục đích, prompt, quyết định, kiểm chứng + commit) |
| [`timeline.md`](timeline.md) | Chronological progress timeline theo mẫu mục VIII: trạng thái ban đầu → AI làm gì → output → người đánh giá → quyết định → cài đặt → kiểm chứng → bài học. Gồm cả *output evaluation* và *human verification record* |
| [`prompts/`](prompts/) | Complete prompt log: nguyên văn prompt theo từng người, từng phiên |
| [`contribution-map.md`](contribution-map.md) | Contribution map: phần nào AI hỗ trợ, ai chịu trách nhiệm và đã kiểm tra |
| [`reflection.md`](reflection.md) | Reflection của từng thành viên (mỗi người tự viết) |

## Quy ước ghi

- **ID** theo người để không trùng khi nhiều người ghi song song: `AI-TUAN-001`, `AI-DAO-001`, `AI-HIEN-001`, `AI-KHAI-001`.
- **Quyết định**: `Accepted` (dùng nguyên), `Modified` (người sửa/đổi hướng), `Rejected` (không dùng), `Learning only` (chỉ để hiểu).
- **Kiểm chứng**: ghi việc người đã làm để xác nhận (chạy test/CI, đối chiếu BR, review PR…) và link PR/commit. Không ghi "đã kiểm tra" chung chung.
- **Không** đưa vào prompt hay vào các file này: mật khẩu, `Jwt:Key`, chuỗi kết nối, email/dữ liệu cá nhân thật (mục III).
- Ghi ngay trong ngày, cùng PR với phần việc AI hỗ trợ hoặc PR riêng `docs(ai): ...`.
