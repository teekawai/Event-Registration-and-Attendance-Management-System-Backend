# Repositories

Nơi truy vấn DB qua `AppDbContext`. Mỗi nhóm chức năng 1 thư mục con (`Events/`, `Registrations/`...) chứa cặp `IXxxRepository` + `XxxRepository`; service gọi repository, controller không gọi thẳng repository hay `AppDbContext`.
