#!/usr/bin/env bash
# Khôi phục DB SEvent từ file .bak (#98). GHI ĐÈ toàn bộ dữ liệu hiện tại.
#   ./deploy/restore-db.sh backups/sevent-20261220-020000Z.bak
# Dừng api (ngắt kết nối), RESTORE ... WITH REPLACE, chạy lại db-init (login sevent_app ↔ user trong DB) và api.
set -euo pipefail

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

"${compose[@]}" stop api
"${compose[@]}" exec -T db mkdir -p /var/opt/mssql/backup
"${compose[@]}" cp "$src" "db:$remote"
# docker cp giữ uid của file nguồn; SQL Server chạy bằng user mssql phải đọc được
"${compose[@]}" exec -T -u root db chown mssql "$remote"
sql "RESTORE VERIFYONLY FROM DISK = N'$remote' WITH CHECKSUM"
sql "ALTER DATABASE [$db_name] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [$db_name] FROM DISK = N'$remote' WITH REPLACE; ALTER DATABASE [$db_name] SET MULTI_USER"
"${compose[@]}" exec -T db rm -f "$remote"

# User sevent_app trong bản sao lưu có SID của login lúc sao lưu: chạy lại db-init để gắn lại login
"${compose[@]}" run --rm --no-deps db-init
"${compose[@]}" start api
echo "Đã khôi phục [$db_name] từ $src"
