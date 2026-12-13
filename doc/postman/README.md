# Postman collection

Mỗi nhóm endpoint trong `doc/api-contract.md` mục 2 có một collection, mỗi endpoint có ít nhất 1 request thành công và 1 request lỗi (CONTRIBUTING mục 8).

| Collection | Endpoint |
|---|---|
| `sevent-auth` | #1–#3a Auth |
| `sevent-users` | #4–#6 Người dùng |
| `sevent-categories` | #7–#10 Loại sự kiện |
| `sevent-venues` | #11–#15 Địa điểm |
| `sevent-events` | #16–#22 Sự kiện |
| `sevent-sessions` | #23–#26 Phiên |
| `sevent-staffing` | #27–#32, #34 Staff, Speaker |
| `sevent-registrations` | #35–#40 Đăng ký |
| `sevent-attendance` | #33, #41–#43 Điểm danh |
| `sevent-feedback` | #44–#45 Đánh giá |
| `sevent-certificates` | #46–#49 Chứng nhận |
| `sevent-xml` | #50–#52 Nhập/xuất XML |
| `sevent-reports` | #53–#56 Báo cáo |

## Cách chạy

1. Chạy API trên DB đã seed demo (NFR-08): `dotnet run --project Event-Registration-and-Attendance-Management-System-Backend -- --seed`, xem `CLAUDE.md` mục Lệnh.
2. Import mọi file `*.postman_collection.json` và `sevent-local.postman_environment.json`, chọn environment **SEvent – local**.
3. Trong environment, đặt `demoPassword` là giá trị `Seed:DemoPassword` lúc seed (chỉ lưu ở Current value, không commit). Đổi `baseUrl` nếu cần: `http://localhost:5111/api` khi chạy `dotnet run`, `http://localhost:<API_PORT>/api` (mặc định 8080) khi chạy `docker compose`, URL deploy khi demo.
4. Chạy các request `#2 POST /auth/login` trong `sevent-auth`: mỗi request lưu access token của một role (`adminToken`, `organiserToken`, `otherOrganiserToken`, `staffToken`, `otherStaffToken`, `speakerToken`, `participantToken`) vào environment; riêng request Participant lưu thêm `refreshToken` cho #3a.
5. Chạy các collection khác. Biến trong environment được ưu tiên hơn biến của collection, nên token vừa lưu được dùng luôn. Các id (`eventId`, `sessionId`, `registrationId`…) vẫn là biến của từng collection: sửa theo dữ liệu đang có, mô tả mỗi collection ghi biến nào lấy từ đâu.

Access token hết hạn theo BR-03: chạy lại request đăng nhập, hoặc `#3a POST /auth/refresh`.
