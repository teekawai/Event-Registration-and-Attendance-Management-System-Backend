#!/usr/bin/env bash
# Sao lưu DB SEvent trên VPS (#98). Chạy trong thư mục repo, cạnh .env:
#   ./deploy/backup-db.sh            # giữ 14 bản mới nhất trong ./backups
#   KEEP=30 ./deploy/backup-db.sh
# Tạo file .bak (BACKUP ... WITH CHECKSUM), kiểm tra bằng RESTORE VERIFYONLY, chép ra ./backups trên VPS.
set -euo pipefail

cd "$(dirname "$0")/.."
compose=(docker compose -f compose.yaml -f compose.prod.yaml)
db_name="$(grep -E '^DB_NAME=' .env | cut -d= -f2- || true)"
db_name="${db_name:-sevent}"
keep="${KEEP:-14}"
file="${db_name}-$(date -u +%Y%m%d-%H%M%SZ).bak"
remote="/var/opt/mssql/backup/$file"

# Mật khẩu sa lấy từ biến môi trường của container db, không đi qua dòng lệnh trên VPS
sql() {
  "${compose[@]}" exec -T db bash -c \
    'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q "$1"' _ "$1"
}

"${compose[@]}" exec -T db mkdir -p /var/opt/mssql/backup
sql "BACKUP DATABASE [$db_name] TO DISK = N'$remote' WITH INIT, CHECKSUM, NAME = N'$file'"
sql "RESTORE VERIFYONLY FROM DISK = N'$remote' WITH CHECKSUM"

mkdir -p backups
chmod 700 backups
"${compose[@]}" cp "db:$remote" "backups/$file"
"${compose[@]}" exec -T db rm -f "$remote"

# Chỉ giữ $keep bản mới nhất
ls -1t backups/"$db_name"-*.bak | tail -n +"$((keep + 1))" | xargs -r rm -f
echo "Đã sao lưu: backups/$file ($(du -h "backups/$file" | cut -f1))"
