-- Tạo login sevent_app cho API với quyền tối thiểu (chỉ đọc/ghi dữ liệu, không đổi schema).
-- Chạy bằng service db-init trong compose.prod.yaml sau khi migration đã tạo DB; chạy lại an toàn.
-- Biến $(DB_NAME), $(APP_DB_PASSWORD) lấy từ biến môi trường. Mật khẩu không được chứa dấu nháy đơn.
SET NOCOUNT ON;

DECLARE @password nvarchar(128) = N'$(APP_DB_PASSWORD)';
DECLARE @sql nvarchar(max) =
    CASE WHEN SUSER_ID(N'sevent_app') IS NULL THEN N'CREATE' ELSE N'ALTER' END
    + N' LOGIN [sevent_app] WITH PASSWORD = ' + QUOTENAME(@password, '''') + N';';
EXEC (@sql);
GO

USE [$(DB_NAME)];
GO

IF USER_ID(N'sevent_app') IS NULL
    CREATE USER [sevent_app] FOR LOGIN [sevent_app];
ELSE
    -- DB khôi phục từ bản sao lưu ở server khác: gắn lại user với login hiện tại (SID khác)
    ALTER USER [sevent_app] WITH LOGIN = [sevent_app];
ALTER ROLE db_datareader ADD MEMBER [sevent_app];
ALTER ROLE db_datawriter ADD MEMBER [sevent_app];
GO
