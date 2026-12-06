# SEvent – API Contract

> Phiên bản 1.1, ngày 06/12/2026. Danh sách endpoint mà FE và BE thống nhất. Base URL: `{API_URL}/api`, Swagger: `{API_URL}/swagger`.
> Thêm/bớt/đổi endpoint phải sửa file này **trong cùng PR** với code và báo cho bên FE.
> Cột `#` là số cố định, use case trong `srs/use-cases/` dùng số này để tham chiếu; không đánh lại số.

| # | Method | Endpoint | Mô tả |
|---|---|---|---|
| **Auth** ||||
| 1 | POST | `/auth/register` | Tự đăng ký tài khoản Participant, đăng nhập luôn sau khi đăng ký |
| 2 | POST | `/auth/login` | Đăng nhập bằng email + mật khẩu, trả access token và refresh token |
| 3 | GET | `/auth/me` | Thông tin và role của người đang đăng nhập |
| 3a | POST | `/auth/refresh` | Đổi refresh token lấy access token mới |
| **Users** ||||
| 4 | GET | `/users` | Danh sách người dùng (tìm, lọc role, phân trang) |
| 5 | POST | `/users/organisers` | Admin tạo tài khoản Organiser |
| 6 | GET | `/users/organisers/options` | Danh sách Organiser gọn cho dropdown |
| **Categories** ||||
| 7 | GET | `/categories` | Danh sách loại sự kiện chưa xóa |
| 8 | POST | `/categories` | Thêm loại sự kiện |
| 9 | PUT | `/categories/{id}` | Sửa loại sự kiện |
| 10 | DELETE | `/categories/{id}` | Xóa mềm loại sự kiện |
| **Venues** ||||
| 11 | GET | `/venues` | Danh sách địa điểm (tìm, lọc, phân trang) |
| 12 | GET | `/venues/{id}` | Chi tiết một địa điểm |
| 13 | POST | `/venues` | Thêm địa điểm |
| 14 | PUT | `/venues/{id}` | Sửa địa điểm |
| 15 | DELETE | `/venues/{id}` | Xóa mềm địa điểm |
| **Events** ||||
| 16 | GET | `/events` | Danh sách sự kiện, phạm vi theo role người gọi |
| 17 | GET | `/events/{id}` | Chi tiết sự kiện kèm các phiên |
| 18 | POST | `/events` | Admin tạo sự kiện `Draft` và gán Organiser |
| 19 | PUT | `/events/{id}` | Sửa thông tin sự kiện |
| 20 | DELETE | `/events/{id}` | Xóa sự kiện `Draft` |
| 21 | POST | `/events/{id}/status` | Chuyển trạng thái sự kiện |
| 22 | GET | `/events/{id}/status-history` | Lịch sử đổi trạng thái sự kiện |
| **Sessions** ||||
| 23 | GET | `/events/{eventId}/sessions` | Danh sách phiên của sự kiện |
| 24 | POST | `/events/{eventId}/sessions` | Thêm phiên |
| 25 | PUT | `/sessions/{id}` | Sửa phiên |
| 26 | DELETE | `/sessions/{id}` | Xóa phiên chưa có lượt đăng ký |
| **Staff & Speaker** ||||
| 27 | GET | `/events/{eventId}/staff` | Danh sách Staff của sự kiện |
| 28 | POST | `/events/{eventId}/staff` | Gán Staff vào sự kiện (tài khoản dùng lại được, tạo mới nếu chưa có) |
| 29 | DELETE | `/events/{eventId}/staff/{userId}` | Gỡ Staff khỏi sự kiện |
| 30 | GET | `/sessions/{sessionId}/speakers` | Danh sách Speaker của phiên |
| 31 | POST | `/sessions/{sessionId}/speakers` | Gán Speaker vào phiên (tài khoản dùng lại được, tạo mới nếu chưa có) |
| 32 | DELETE | `/sessions/{sessionId}/speakers/{userId}` | Gỡ Speaker khỏi phiên |
| 33 | GET | `/me/staff-sessions` | Các phiên Staff đang đăng nhập được gán |
| 34 | GET | `/me/speaker-sessions` | Các phiên Speaker đang đăng nhập được gán |
| **Registrations** ||||
| 35 | POST | `/sessions/{sessionId}/registrations` | Đăng ký phiên, kết quả `Confirmed` hoặc `Waitlisted` |
| 36 | GET | `/me/registrations` | Các lượt đăng ký của Participant đang đăng nhập |
| 37 | POST | `/registrations/{id}/cancel` | Hủy lượt đăng ký, tự đẩy danh sách chờ |
| 38 | GET | `/sessions/{sessionId}/registrations` | Danh sách lượt đăng ký của phiên |
| 39 | GET | `/registrations/{id}` | Chi tiết lượt đăng ký kèm lịch sử trạng thái |
| 40 | GET | `/sessions/{sessionId}/waitlist` | Danh sách chờ của phiên theo thứ tự |
| **Attendance** ||||
| 41 | POST | `/sessions/{sessionId}/attendance/check-in` | Check-in bằng mã đăng ký hoặc email |
| 42 | POST | `/sessions/{sessionId}/attendance/finalize` | Chốt điểm danh, đánh dấu vắng các lượt còn `Confirmed` |
| 43 | GET | `/sessions/{sessionId}/attendance/summary` | Số liệu điểm danh của phiên |
| **Feedback** ||||
| 44 | POST | `/registrations/{id}/feedback` | Gửi đánh giá cho phiên đã có mặt |
| 45 | GET | `/sessions/{sessionId}/feedbacks` | Danh sách đánh giá và điểm trung bình của phiên |
| **Certificates** ||||
| 46 | GET | `/events/{eventId}/certificates/eligibility` | Danh sách xét điều kiện chứng nhận |
| 47 | POST | `/events/{eventId}/certificates/issue` | Cấp chứng nhận cho mọi người đủ điều kiện |
| 48 | GET | `/me/certificates` | Chứng nhận của Participant đang đăng nhập |
| 49 | GET | `/certificates/{id}` | Chi tiết một chứng nhận để in |
| **XML** ||||
| 50 | GET | `/events/{eventId}/registrations/export` | Xuất danh sách đăng ký ra file XML |
| 51 | POST | `/events/{eventId}/registrations/import` | Nhập danh sách đăng ký từ file XML |
| 52 | GET | `/xml/registrations.xsd` | Tải file XSD |
| **Reports** ||||
| 53 | GET | `/reports/summary` | KPI và bảng tổng hợp theo nhóm |
| 54 | GET | `/reports/trend` | Số lượt đăng ký mới theo ngày |
| 55 | GET | `/reports/details` | Drill-down: danh sách lượt tạo nên một con số |
| 56 | GET | `/reports/export` | Xuất bảng tổng hợp ra CSV hoặc XML |

Đăng xuất không có endpoint: FE xóa access token và refresh token (BR-03).
