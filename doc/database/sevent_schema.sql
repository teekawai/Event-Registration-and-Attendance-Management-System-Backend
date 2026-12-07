-- SEvent – Event Registration & Attendance Management System
-- SQL Server schema. File này SINH TỪ model EF Core (sau mọi migration trong Models/Migrations) bằng
--   dotnet ef dbcontext script --project Event-Registration-and-Attendance-Management-System-Backend
-- rồi bỏ các dòng GO.
-- Nguồn sự thật là entity + Models/Configurations; đổi schema thì thêm migration mới rồi sinh lại file này.
-- Lịch sử thiết kế: 03/12 bản Postgres; 05/12 bỏ 16 cột, 1 Organiser nhiều sự kiện, thêm users.phone/organization;
-- 07/12 chuyển sang SQL Server, thêm users.managed_by_id (BR-07), bỏ events.min_attendance_rate (BR-12 đã bỏ);
-- 07/12 (2, migration UserRolesAndActivation): users.role -> bảng user_roles (A1, nhiều role), bỏ users.managed_by_id
-- (BR-07), users.password_hash cho phép NULL = tài khoản chưa kích hoạt (A4), thêm users.activation_code_hash (BR-08).
--
-- Đã chốt 07/12: cột thời gian là datetimeoffset, luôn ghi giờ UTC (+00:00) (A5).
-- Chưa chốt (đề xuất, chờ nhóm xác nhận):
--   * Cột chữ người dùng nhập: nvarchar (tiếng Việt có dấu); mã, enum, hash, SĐT: varchar.
-- Ghi chú SQL Server:
--   * Unique không phân biệt hoa thường nhờ collation mặc định *_CI_AS (BR-40, email).
--   * Index lọc (WHERE ...) cần SET QUOTED_IDENTIFIER ON khi ghi dữ liệu bằng sqlcmd (thêm cờ -I); EF Core đã bật sẵn.
--   * FK tới users đều NO ACTION, trừ users -> user_roles (CASCADE). Cascade còn có events -> sessions/event_staff/
--     event_status_history, sessions -> session_speakers, registrations -> registration_status_history.

CREATE TABLE [categories] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(100) NOT NULL,
    [description] nvarchar(500) NULL,
    [is_deleted] bit NOT NULL,
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_categories] PRIMARY KEY ([id])
);

CREATE TABLE [users] (
    [id] int NOT NULL IDENTITY,
    [email] nvarchar(255) NOT NULL,
    [password_hash] varchar(255) NULL,
    [full_name] nvarchar(100) NOT NULL,
    [phone] varchar(20) NULL,
    [organization] nvarchar(200) NULL,
    [activation_code_hash] varchar(100) NULL,
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_users] PRIMARY KEY ([id])
);

CREATE TABLE [venues] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(150) NOT NULL,
    [address] nvarchar(300) NOT NULL,
    [capacity] int NOT NULL,
    [is_deleted] bit NOT NULL,
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_venues] PRIMARY KEY ([id]),
    CONSTRAINT [ck_venues_capacity] CHECK (capacity > 0)
);

CREATE TABLE [events] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(200) NOT NULL,
    [description] nvarchar(max) NULL,
    [category_id] int NOT NULL,
    [organiser_id] int NOT NULL,
    [start_at] datetimeoffset NOT NULL,
    [end_at] datetimeoffset NOT NULL,
    [registration_deadline] datetimeoffset NOT NULL,
    [status] varchar(30) NOT NULL DEFAULT 'Draft',
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_events] PRIMARY KEY ([id]),
    CONSTRAINT [ck_events_dates] CHECK (end_at > start_at),
    CONSTRAINT [ck_events_deadline] CHECK (registration_deadline <= start_at),
    CONSTRAINT [ck_events_status] CHECK (status IN ('Draft','Published','RegistrationClosed','Completed','Cancelled')),
    CONSTRAINT [fk_events_categories_category_id] FOREIGN KEY ([category_id]) REFERENCES [categories] ([id]) ON DELETE NO ACTION,
    CONSTRAINT [fk_events_users_organiser_id] FOREIGN KEY ([organiser_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [user_roles] (
    [user_id] int NOT NULL,
    [role] varchar(20) NOT NULL,
    CONSTRAINT [pk_user_roles] PRIMARY KEY ([user_id], [role]),
    CONSTRAINT [ck_user_roles_role] CHECK (role IN ('Admin','Organiser','Staff','Speaker','Participant')),
    CONSTRAINT [fk_user_roles_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([id]) ON DELETE CASCADE
);

CREATE TABLE [certificates] (
    [id] int NOT NULL IDENTITY,
    [event_id] int NOT NULL,
    [participant_id] int NOT NULL,
    [issued_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_certificates] PRIMARY KEY ([id]),
    CONSTRAINT [fk_certificates_events_event_id] FOREIGN KEY ([event_id]) REFERENCES [events] ([id]) ON DELETE NO ACTION,
    CONSTRAINT [fk_certificates_users_participant_id] FOREIGN KEY ([participant_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [event_staff] (
    [event_id] int NOT NULL,
    [user_id] int NOT NULL,
    CONSTRAINT [pk_event_staff] PRIMARY KEY ([event_id], [user_id]),
    CONSTRAINT [fk_event_staff_events_event_id] FOREIGN KEY ([event_id]) REFERENCES [events] ([id]) ON DELETE CASCADE,
    CONSTRAINT [fk_event_staff_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [event_status_history] (
    [id] int NOT NULL IDENTITY,
    [event_id] int NOT NULL,
    [from_status] varchar(30) NULL,
    [to_status] varchar(30) NOT NULL,
    [changed_by_id] int NOT NULL,
    [changed_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [note] nvarchar(500) NULL,
    CONSTRAINT [pk_event_status_history] PRIMARY KEY ([id]),
    CONSTRAINT [fk_event_status_history_events_event_id] FOREIGN KEY ([event_id]) REFERENCES [events] ([id]) ON DELETE CASCADE,
    CONSTRAINT [fk_event_status_history_users_changed_by_id] FOREIGN KEY ([changed_by_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [sessions] (
    [id] int NOT NULL IDENTITY,
    [event_id] int NOT NULL,
    [title] nvarchar(200) NOT NULL,
    [venue_id] int NOT NULL,
    [start_at] datetimeoffset NOT NULL,
    [end_at] datetimeoffset NOT NULL,
    [capacity] int NOT NULL,
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_sessions] PRIMARY KEY ([id]),
    CONSTRAINT [ck_sessions_capacity] CHECK (capacity > 0),
    CONSTRAINT [ck_sessions_time] CHECK (end_at > start_at),
    CONSTRAINT [fk_sessions_events_event_id] FOREIGN KEY ([event_id]) REFERENCES [events] ([id]) ON DELETE CASCADE,
    CONSTRAINT [fk_sessions_venues_venue_id] FOREIGN KEY ([venue_id]) REFERENCES [venues] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [registrations] (
    [id] int NOT NULL IDENTITY,
    [code] varchar(10) NOT NULL,
    [session_id] int NOT NULL,
    [participant_id] int NOT NULL,
    [status] varchar(20) NOT NULL,
    [source] varchar(10) NOT NULL DEFAULT 'Web',
    [registered_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [check_in_at] datetimeoffset NULL,
    [updated_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_registrations] PRIMARY KEY ([id]),
    CONSTRAINT [ck_registrations_attended] CHECK (status <> 'Attended' OR check_in_at IS NOT NULL),
    CONSTRAINT [ck_registrations_source] CHECK (source IN ('Web','XmlImport')),
    CONSTRAINT [ck_registrations_status] CHECK (status IN ('Confirmed','Waitlisted','Cancelled','Attended','Absent')),
    CONSTRAINT [fk_registrations_sessions_session_id] FOREIGN KEY ([session_id]) REFERENCES [sessions] ([id]) ON DELETE NO ACTION,
    CONSTRAINT [fk_registrations_users_participant_id] FOREIGN KEY ([participant_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [session_speakers] (
    [session_id] int NOT NULL,
    [user_id] int NOT NULL,
    CONSTRAINT [pk_session_speakers] PRIMARY KEY ([session_id], [user_id]),
    CONSTRAINT [fk_session_speakers_sessions_session_id] FOREIGN KEY ([session_id]) REFERENCES [sessions] ([id]) ON DELETE CASCADE,
    CONSTRAINT [fk_session_speakers_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [feedbacks] (
    [id] int NOT NULL IDENTITY,
    [registration_id] int NOT NULL,
    [rating] smallint NOT NULL,
    [comment] nvarchar(1000) NULL,
    [created_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [pk_feedbacks] PRIMARY KEY ([id]),
    CONSTRAINT [ck_feedbacks_rating] CHECK (rating BETWEEN 1 AND 5),
    CONSTRAINT [fk_feedbacks_registrations_registration_id] FOREIGN KEY ([registration_id]) REFERENCES [registrations] ([id]) ON DELETE NO ACTION
);

CREATE TABLE [registration_status_history] (
    [id] int NOT NULL IDENTITY,
    [registration_id] int NOT NULL,
    [from_status] varchar(20) NULL,
    [to_status] varchar(20) NOT NULL,
    [changed_by_id] int NULL,
    [changed_at] datetimeoffset NOT NULL DEFAULT (SYSUTCDATETIME()),
    [note] nvarchar(500) NULL,
    CONSTRAINT [pk_registration_status_history] PRIMARY KEY ([id]),
    CONSTRAINT [fk_registration_status_history_registrations_registration_id] FOREIGN KEY ([registration_id]) REFERENCES [registrations] ([id]) ON DELETE CASCADE,
    CONSTRAINT [fk_registration_status_history_users_changed_by_id] FOREIGN KEY ([changed_by_id]) REFERENCES [users] ([id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [ix_categories_name] ON [categories] ([name]) WHERE is_deleted = 0;

CREATE UNIQUE INDEX [ix_certificates_event_id_participant_id] ON [certificates] ([event_id], [participant_id]);

CREATE INDEX [ix_certificates_participant_id] ON [certificates] ([participant_id]);

CREATE INDEX [ix_event_staff_user_id] ON [event_staff] ([user_id]);

CREATE INDEX [ix_event_status_history_changed_by_id] ON [event_status_history] ([changed_by_id]);

CREATE INDEX [ix_event_status_history_event_id_changed_at] ON [event_status_history] ([event_id], [changed_at]);

CREATE INDEX [ix_events_category_id] ON [events] ([category_id]);

CREATE INDEX [ix_events_organiser_id] ON [events] ([organiser_id]);

CREATE INDEX [ix_events_status_start_at] ON [events] ([status], [start_at]);

CREATE UNIQUE INDEX [ix_feedbacks_registration_id] ON [feedbacks] ([registration_id]);

CREATE INDEX [ix_registration_status_history_changed_by_id] ON [registration_status_history] ([changed_by_id]);

CREATE INDEX [ix_registration_status_history_registration_id_changed_at] ON [registration_status_history] ([registration_id], [changed_at]);

CREATE UNIQUE INDEX [ix_registrations_code] ON [registrations] ([code]);

CREATE INDEX [ix_registrations_participant_id] ON [registrations] ([participant_id]);

CREATE INDEX [ix_registrations_session_id_status_registered_at] ON [registrations] ([session_id], [status], [registered_at]);

CREATE UNIQUE INDEX [ux_registrations_active] ON [registrations] ([session_id], [participant_id]) WHERE status <> 'Cancelled';

CREATE INDEX [ix_session_speakers_user_id] ON [session_speakers] ([user_id]);

CREATE INDEX [ix_sessions_event_id_start_at] ON [sessions] ([event_id], [start_at]);

CREATE INDEX [ix_sessions_venue_id_start_at] ON [sessions] ([venue_id], [start_at]);

CREATE INDEX [ix_user_roles_role] ON [user_roles] ([role]);

CREATE UNIQUE INDEX [ix_users_email] ON [users] ([email]);

CREATE UNIQUE INDEX [ix_venues_name] ON [venues] ([name]) WHERE is_deleted = 0;
