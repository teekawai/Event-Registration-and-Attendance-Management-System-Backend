#!/usr/bin/env bash
# Khôi phục DB SEvent từ file .bak (#98). GHI ĐÈ toàn bộ dữ liệu hiện tại.
#   ./deploy/restore-db.sh backups/sevent-20261220-020000Z.bak
# Kiểm tra file (api vẫn chạy), dừng api, RESTORE ... WITH REPLACE, chạy lại db-init (login sevent_app ↔ user trong DB) và api.
# Lỗi sau khi đã dừng api: script vẫn mở lại DB (MULTI_USER) và chạy lại api rồi mới thoát.
# -E: trap ERR chạy cả khi lỗi nằm trong hàm (sql)
set -Eeuo pipefail

cd "$(dirname "$0")/.."
src="${1:?Cần đường dẫn file .bak, vd backups/sevent-20261220-020000Z.bak}"
[ -f "$src" ] || { echo "Không thấy file $src" >&2; exit 1; }
compose=(docker compose -f compose.yaml -f compose.prod.yaml)
db_name="$(grep -E '^DB_NAME=' .env | cut -d= -f2- || true)"
db_name="${db_name:-sevent}"
remote="/var/opt/mssql/backup/restore.bak"

read -rp "Ghi đè DB [$db_name] bằng $src? Gõ tên DB để xác nhận: " answer
[ "$answer" = "$db_name" ] || { echo "Đã hủy."; exit 1; }

sql() {
  "${compose[@]}" exec -T db bash -c \
    'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q "$1"' _ "$1"
}
remove_tmp() { "${compose[@]}" exec -T db rm -f "$remote" >/dev/null 2>&1 || true; }

"${compose[@]}" exec -T db mkdir -p /var/opt/mssql/backup
"${compose[@]}" cp "$src" "db:$remote"
# docker cp giữ uid của file nguồn; SQL Server chạy bằng user mssql phải đọc được
"${compose[@]}" exec -T -u root db chown mssql "$remote"
# Kiểm tra trước khi dừng api: file hỏng thì web vẫn chạy, DB không bị đụng tới
if ! sql "RESTORE VERIFYONLY FROM DISK = N'$remote' WITH CHECKSUM"; then
  remove_tmp
  echo "File $src không hợp lệ; DB và api giữ nguyên." >&2
  exit 1
fi

# RESTORE lỗi thì cả batch dừng, ALTER ... MULTI_USER phía sau không chạy: DB kẹt ở SINGLE_USER và api đang tắt
on_error() {
  echo "Khôi phục THẤT BẠI. Đang mở lại DB và chạy lại api..." >&2
  # DB đang RESTORING (đã bị ghi đè dở) thì không ALTER được: phải chạy lại script với file .bak tốt
  sql "IF DATABASEPROPERTYEX(N'$db_name', 'Status') = 'ONLINE' ALTER DATABASE [$db_name] SET MULTI_USER" || true
  remove_tmp
  "${compose[@]}" start api || true
  echo "Kiểm tra trạng thái DB; nếu là RESTORING thì chạy lại script với file .bak tốt (doc/deploy.md mục 7)." >&2
}
trap on_error ERR

"${compose[@]}" stop api
sql "ALTER DATABASE [$db_name] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [$db_name] FROM DISK = N'$remote' WITH REPLACE; ALTER DATABASE [$db_name] SET MULTI_USER"
remove_tmp

# User sevent_app trong bản sao lưu có SID của login lúc sao lưu: chạy lại db-init để gắn lại login
"${compose[@]}" run --rm --no-deps db-init
"${compose[@]}" start api
trap - ERR
echo "Đã khôi phục [$db_name] từ $src"
