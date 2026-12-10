-- Dữ liệu cho ví dụ tính tay trong doc/srs/report-spec.md mục 7.
-- Chạy trên DB TRỐNG đã có schema (sevent_schema.sql hoặc dotnet ef database update), KHÔNG chạy trên DB seed/deploy.
-- Id được ghi cứng (IDENTITY_INSERT) để câu SQL đối chiếu trong report-spec dùng đúng số.
-- Thời gian ghi giờ UTC (A5); chú thích bên cạnh là giờ Việt Nam.
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;

SET IDENTITY_INSERT categories ON;
INSERT INTO categories (id, name, is_deleted) VALUES
    (1, N'Hội thảo', 0),
    (2, N'Ngày hội việc làm', 0);
SET IDENTITY_INSERT categories OFF;

-- password_hash là chuỗi giả: dữ liệu này chỉ để tính báo cáo, không dùng để đăng nhập.
SET IDENTITY_INSERT users ON;
INSERT INTO users (id, email, password_hash, full_name) VALUES
    (1, 'org1@example.com', 'x', N'Organiser Một'),
    (2, 'org2@example.com', 'x', N'Organiser Hai'),
    (11, 'p1@example.com', 'x', N'Người tham gia 1'),
    (12, 'p2@example.com', 'x', N'Người tham gia 2'),
    (13, 'p3@example.com', 'x', N'Người tham gia 3'),
    (14, 'p4@example.com', 'x', N'Người tham gia 4'),
    (15, 'p5@example.com', 'x', N'Người tham gia 5'),
    (16, 'p6@example.com', 'x', N'Người tham gia 6');
SET IDENTITY_INSERT users OFF;

INSERT INTO user_roles (user_id, role) VALUES
    (1, 'Organiser'), (2, 'Organiser'),
    (11, 'Participant'), (12, 'Participant'), (13, 'Participant'),
    (14, 'Participant'), (15, 'Participant'), (16, 'Participant');

SET IDENTITY_INSERT venues ON;
INSERT INTO venues (id, name, address, capacity, is_deleted) VALUES
    (1, N'Hội trường A', N'Số 1 Đường Demo', 100, 0);
SET IDENTITY_INSERT venues OFF;

SET IDENTITY_INSERT events ON;
INSERT INTO events (id, name, category_id, organiser_id, start_at, end_at, registration_deadline, status) VALUES
    (1, N'Hội thảo AI', 1, 1, '2026-11-10T02:00:00+00:00', '2026-12-01T05:00:00+00:00', '2026-11-09T00:00:00+00:00', 'Completed'),
    (2, N'Ngày hội việc làm 2026', 2, 2, '2026-10-31T17:00:00+00:00', '2026-11-01T10:00:00+00:00', '2026-10-30T00:00:00+00:00', 'Published'),
    (3, N'Hội thảo đã hủy', 1, 1, '2026-11-15T02:00:00+00:00', '2026-11-15T10:00:00+00:00', '2026-11-14T00:00:00+00:00', 'Cancelled');
SET IDENTITY_INSERT events OFF;

SET IDENTITY_INSERT sessions ON;
INSERT INTO sessions (id, event_id, title, venue_id, start_at, end_at, capacity) VALUES
    (1, 1, N'AI cơ bản', 1, '2026-11-10T02:00:00+00:00', '2026-11-10T04:00:00+00:00', 4),   -- VN 10/11 09:00
    (2, 1, N'AI nâng cao', 1, '2026-11-30T17:30:00+00:00', '2026-12-01T05:00:00+00:00', 3), -- VN 01/12 00:30: ngoài khoảng lọc
    (3, 2, N'Gặp nhà tuyển dụng', 1, '2026-10-31T17:00:00+00:00', '2026-11-01T10:00:00+00:00', 3), -- VN 01/11 00:00: trong khoảng lọc
    (4, 3, N'Phiên của sự kiện đã hủy', 1, '2026-11-15T02:00:00+00:00', '2026-11-15T04:00:00+00:00', 5);
SET IDENTITY_INSERT sessions OFF;

SET IDENTITY_INSERT registrations ON;
INSERT INTO registrations (id, code, session_id, participant_id, status, registered_at, check_in_at) VALUES
    -- Phiên 1 (capacity 4): 3 Attended, 1 Absent, 1 Cancelled, 1 Waitlisted
    (1, 'AAAAAAA1', 1, 11, 'Attended',   '2026-11-01T01:00:00+00:00', '2026-11-10T01:50:00+00:00'), -- VN 01/11
    (2, 'AAAAAAA2', 1, 12, 'Attended',   '2026-11-01T16:30:00+00:00', '2026-11-10T01:55:00+00:00'), -- VN 01/11 23:30
    (3, 'AAAAAAA3', 1, 13, 'Absent',     '2026-11-01T17:30:00+00:00', NULL),                        -- VN 02/11 00:30
    (4, 'AAAAAAA4', 1, 16, 'Attended',   '2026-11-02T03:00:00+00:00', '2026-11-10T02:05:00+00:00'), -- VN 02/11
    (5, 'AAAAAAA5', 1, 14, 'Cancelled',  '2026-11-03T02:00:00+00:00', NULL),                        -- VN 03/11
    (6, 'AAAAAAA6', 1, 15, 'Waitlisted', '2026-11-03T05:00:00+00:00', NULL),                        -- VN 03/11
    -- Phiên 2: ngoài khoảng lọc, không được tính
    (7, 'AAAAAAA7', 2, 11, 'Confirmed',  '2026-11-04T02:00:00+00:00', NULL),
    -- Phiên 3 (capacity 3): 2 Confirmed, 1 Cancelled; đăng ký trước ngày from vẫn tính vì lọc theo ngày bắt đầu phiên
    (8, 'AAAAAAA8', 3, 11, 'Confirmed',  '2026-10-20T02:00:00+00:00', NULL),                        -- VN 20/10
    (9, 'AAAAAAA9', 3, 12, 'Confirmed',  '2026-10-20T03:00:00+00:00', NULL),                        -- VN 20/10
    (10, 'AAAAAAB1', 3, 14, 'Cancelled', '2026-10-25T02:00:00+00:00', NULL),                        -- VN 25/10
    -- Phiên 4: sự kiện Cancelled, không được tính
    (11, 'AAAAAAB2', 4, 11, 'Cancelled', '2026-11-05T02:00:00+00:00', NULL),
    (12, 'AAAAAAB3', 4, 12, 'Cancelled', '2026-11-05T03:00:00+00:00', NULL);
SET IDENTITY_INSERT registrations OFF;

INSERT INTO feedbacks (registration_id, rating) VALUES
    (1, 5), (2, 4), (4, 4);

INSERT INTO certificates (event_id, participant_id) VALUES
    (1, 11), (1, 12), (1, 16);
