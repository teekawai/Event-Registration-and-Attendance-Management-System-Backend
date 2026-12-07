# FR-PA-01: Đăng ký tài khoản

- **Actor:** Khách
- **Tiền điều kiện:** Chưa đăng nhập.
- **Quy tắc liên quan:** [BR-01](../01-business-rules.md), [BR-05](../01-business-rules.md), [BR-06](../01-business-rules.md), A4
- **Quyền:** Public. Xem [ma trận quyền](../00-overview.md#7-ma-trận-phân-quyền).

## Luồng chính
1. Khách mở trang Đăng ký, nhập họ tên, email, mật khẩu, SĐT (không bắt buộc).
2. FE validate (BR-05, BR-06), gọi API.
3. BE tạo tài khoản cá nhân role `Participant` (không chọn được role khác), đăng nhập luôn như FR-CM-01.
   - Nếu email là tài khoản **chưa kích hoạt** (do Organiser gán Staff/Speaker hoặc do nhập XML, A4): BE kích hoạt tài khoản đó thay vì tạo mới: đặt mật khẩu, cập nhật họ tên/SĐT theo form, **giữ nguyên** role, lượt đăng ký và phân công đã có.
4. FE lưu hai token và chuyển tới `/events`.

## Luồng thay thế / lỗi
- 2a. Sai ràng buộc → `400`, lỗi gắn vào ô nhập.
- 3a. Email đã là tài khoản đã kích hoạt (BR-01) → `409 CONFLICT`.

## Dữ liệu
| Trường | Kiểu | Bắt buộc | Ràng buộc |
|---|---|---|---|
| `fullName` | string | ✓ | 2–100 ký tự |
| `email` | string | ✓ | Email hợp lệ, duy nhất toàn hệ thống (BR-01) |
| `password` | string | ✓ | 8–64 ký tự, ≥ 1 chữ cái, ≥ 1 chữ số |
| `phone` | string |  | 9–15 chữ số, cho phép `+` đầu |

## Giao diện (web)
- Trang: `/register`.

## API
Số `#` là số endpoint trong [`api-contract.md`](../../api-contract.md).
- #1 `POST /auth/register`

## Tiêu chí chấp nhận
- [ ] Given request có thêm `role: Admin`, When đăng ký, Then tài khoản vẫn là Participant
- [ ] Given đăng ký thành công, Then đã ở trạng thái đăng nhập, không cần đăng nhập lại
- [ ] Given Organiser đã gán `an@example.com` làm Staff (chưa kích hoạt), When An đăng ký bằng email đó, Then đăng nhập được, `roles` = `Participant`, `Staff`, thấy phiên được gán
- [ ] Given email đã kích hoạt, When đăng ký lại, Then `409`
