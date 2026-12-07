# FR-OR-04: Quản lý Staff

- **Actor:** Organiser, Admin
- **Tiền điều kiện:** Sự kiện thuộc Organiser này.
- **Quy tắc liên quan:** [BR-05](../01-business-rules.md), [BR-06](../01-business-rules.md), [BR-07](../01-business-rules.md)
- **Quyền:** Organiser own (sự kiện có `organiser_id` = mình), Admin. Xem [ma trận quyền](../00-overview.md#7-ma-trận-phân-quyền).

## Luồng chính
1. Organiser mở tab Staff, thấy danh sách Staff đã gán.
2. Bấm "Thêm Staff", nhập email của Staff.
3. Nếu email đã là tài khoản cá nhân (của bất kỳ ai, do ai tạo) → gán luôn, thêm role `Staff` nếu chưa có, không sửa hồ sơ (BR-07).
4. Nếu chưa có → nhập thêm họ tên (bắt buộc), SĐT, đơn vị; BE tạo tài khoản cá nhân **chưa kích hoạt** (`Participant` + `Staff`) rồi gán. Organiser không đặt mật khẩu; FE nhắc Organiser báo người đó vào "Đăng ký" bằng đúng email để kích hoạt (A4).
5. Gỡ: bấm "Gỡ" → chỉ xóa gán, không xóa tài khoản.

## Luồng thay thế / lỗi
- 3a. Email thuộc tài khoản `Admin`/`Organiser` → `409 CONFLICT`.
- 3b. Người này đã được gán vào sự kiện này → `409 CONFLICT`.
- 4a. Email chưa có tài khoản mà thiếu họ tên, hoặc sai BR-06 → `400`.

## Dữ liệu
| Trường | Kiểu | Bắt buộc | Ràng buộc |
|---|---|---|---|
| `email` | string | ✓ | Email hợp lệ, duy nhất toàn hệ thống (BR-01) |
| `fullName` | string | Khi email chưa có tài khoản | BR-06; bị bỏ qua nếu tài khoản đã có |
| `phone, organization` | string |  | BR-06; chỉ dùng khi tạo mới |

## Giao diện (web)
- Tab "Staff" trong `/organiser/events/:id`, modal thêm Staff.

## API
Số `#` là số endpoint trong [`api-contract.md`](../../api-contract.md).
- #27 `GET /events/{eventId}/staff`
- #28 `POST /events/{eventId}/staff`
- #29 `DELETE /events/{eventId}/staff/{userId}`

## Tiêu chí chấp nhận
- [ ] Given email của một Participant đã kích hoạt, When thêm làm Staff, Then được gán, tài khoản có role `Participant` + `Staff`, vẫn đăng ký phiên được
- [ ] Given Staff đã được Organiser A gán, When Organiser B thêm cùng email vào sự kiện của B, Then được gán (BR-07)
- [ ] Given email của tài khoản Organiser, When thêm làm Staff, Then `409`
- [ ] Given email chưa có tài khoản, When thêm kèm họ tên, Then tạo tài khoản chưa kích hoạt; đăng nhập bằng email đó bị `401` cho tới khi người đó Đăng ký (FR-PA-01)
- [ ] Given gỡ Staff khỏi sự kiện, Then Staff vẫn đăng nhập được nhưng không còn thấy phiên của sự kiện đó
- [ ] Given email Staff đã có, kèm họ tên khác, When gán, Then tên tài khoản không đổi (BR-07)
