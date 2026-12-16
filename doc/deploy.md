# Deploy SEvent lên VPS

Nền tảng đã chốt ngày 11/12/2026 (Đạo, #94): **1 VPS Linux chạy `docker compose`**. Cả SQL Server, API và FE chạy trên cùng VPS, Caddy cấp HTTPS và gom FE với API vào 1 domain (NFR-02). Tự deploy khi merge `main`: mục 5.

```
Internet ──443──▶ caddy ─┬─ /api/*, /swagger, /openapi/*, /health ─▶ api:8080 ──▶ db:1433 (SQL Server)
                         └─ còn lại ─────────────────────────────────▶ fe:3000 (React Router SSR)
```

| File | Vai trò |
|---|---|
| `compose.yaml` | SQL Server, migration (EF Core bundle), API. Dùng cả khi chạy local |
| `compose.prod.yaml` | Thêm khi deploy: FE, Caddy, login DB riêng cho API, `restart`, xoay log Docker (10 MB × 3 file mỗi service), không mở cổng DB/API ra ngoài |
| `deploy/Caddyfile` | Định tuyến theo đường dẫn, HTTPS tự động |
| `deploy/db-init.sql` | Tạo login `sevent_app` chỉ có `db_datareader` + `db_datawriter`; API không dùng `sa` |
| `.env.prod.example` | Mẫu biến môi trường; trên VPS copy thành `.env` |
| `deploy/deploy.sh` | CD gọi qua SSH: pull image theo commit, `up -d` |
| `deploy/backup-db.sh`, `deploy/restore-db.sh` | Sao lưu, khôi phục DB (mục 7) |
| `.github/workflows/cd.yml` | CD: build image lên GHCR, deploy, kiểm tra sau deploy |

## 1. Chuẩn bị VPS

- Ubuntu 22.04/24.04 (hoặc distro Linux 64-bit khác), **≥ 2 GB RAM** (SQL Server cần tối thiểu 2 GB), ≥ 20 GB đĩa.
- Mở cổng 22, 80, 443. **Không** mở 1433, 8080, 3000.
- Cài Docker Engine + Compose plugin theo hướng dẫn chính thức của Docker.
- Domain: tạo bản ghi `A` trỏ về IP của VPS. Chưa có domain thì dùng `<ip-vps>.sslip.io` (vd `203.0.113.10.sslip.io`), Caddy vẫn xin được chứng chỉ HTTPS.

## 2. Lần deploy đầu

```bash
git clone https://github.com/teekawai/Event-Registration-and-Attendance-Management-System-Backend.git sevent
cd sevent
cp .env.prod.example .env
chmod 600 .env
nano .env    # đặt MSSQL_SA_PASSWORD, APP_DB_PASSWORD, JWT_KEY, SITE_ADDRESS, FE_ORIGIN=https://<SITE_ADDRESS>
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
```

Thứ tự chạy: `db` khỏe → `migrate` áp migration rồi thoát → `db-init` tạo/cập nhật login `sevent_app` rồi thoát → `api`, `fe`, `caddy`.

**Rate limit login/register (#182):** mặc định 20 lần/phút mỗi IP (`AUTH_PERMIT_LIMIT` trong `.env`). Buổi demo cả lớp vào chung một mạng NAT (cùng 1 IP public) thì đặt `AUTH_PERMIT_LIMIT=60` rồi `docker compose -f compose.yaml -f compose.prod.yaml up -d api`; demo xong trả về 20.

Secret chỉ nằm trong `.env` trên VPS (và GitHub Secrets khi làm CD #96), không commit, không dán vào issue/PR/chat.

## 3. Nạp dữ liệu demo (NFR-08)

Chỉ chạy trên DB trống, sau lần deploy đầu:

```bash
read -rs SEED_PW   # gõ mật khẩu demo, không hiện ra màn hình và không vào lịch sử shell
docker compose -f compose.yaml -f compose.prod.yaml run --rm -e Seed__DemoPassword="$SEED_PW" api --seed
unset SEED_PW
```

## 4. Kiểm tra sau deploy

```bash
curl -fsS https://<SITE_ADDRESS>/health          # Healthy (API + DB)
curl -fsS -o /dev/null -w '%{http_code}\n' https://<SITE_ADDRESS>/swagger/index.html   # 200
docker compose -f compose.yaml -f compose.prod.yaml ps    # migrate, db-init: exited (0); còn lại: running
```

Sau đó mở `https://<SITE_ADDRESS>` (FE) và đăng nhập bằng tài khoản demo. Postman: đặt `baseUrl` = `https://<SITE_ADDRESS>/api` (`doc/postman/README.md`).

## 5. Tự deploy khi merge `main` (CD, #96)

`.github/workflows/cd.yml` chạy sau mỗi lần CI xanh trên `main`:

1. **build**: build image `sevent-api`, `sevent-migrator` (từ repo này, tag = SHA commit backend) và `sevent-fe` (từ `main` của repo FE, tag = SHA commit FE), đẩy lên `ghcr.io/teekawai/`, kèm tag `latest`. Hai tag được ghi ở tóm tắt của workflow. Khi chạy do `fe-updated`, image API/migrator của commit đó đã có thì không build lại. VPS không phải build, đỡ tốn RAM.
2. **deploy**: SSH vào VPS, `git checkout` đúng commit, chạy `deploy/deploy.sh <sha> <user> <fe-sha>`: đăng nhập GHCR bằng token tạm của workflow, `pull`, `up -d` (chạy lại `migrate` → `db-init` → `api`, `fe`, `caddy`).
3. **check** (#97): gọi `/health` (chờ tối đa 2 phút), Swagger và trang chủ FE trên `SITE_URL`; lỗi thì workflow đỏ.

Khi biến `VPS_HOST` chưa có thì workflow chỉ build image, bỏ qua deploy và check.

Cấu hình một lần, trong repo Backend → Settings:

| Loại | Tên | Giá trị |
|---|---|---|
| Environment | `production` | Tạo environment (có thể bật "Required reviewers" nếu muốn duyệt tay trước khi deploy) |
| Variable | `VPS_HOST` | IP hoặc domain của VPS |
| Variable | `VPS_USER` | User SSH chỉ dùng để deploy, thuộc nhóm `docker` |
| Variable | `VPS_KNOWN_HOSTS` | Kết quả `ssh-keyscan -t ed25519 <VPS_HOST>` (chạy lúc dựng VPS, đối chiếu fingerprint) |
| Variable | `SITE_URL` | `https://<SITE_ADDRESS>` |
| Variable | `VPS_APP_DIR` | Thư mục repo trên VPS, mặc định `sevent` (tính từ home của `VPS_USER`) |
| Secret | `VPS_SSH_KEY` | Private key ed25519 tạo riêng cho CD; public key thêm vào `~/.ssh/authorized_keys` của `VPS_USER` |

FE merge `main` cũng cần deploy lại: repo FE thêm workflow gọi `repository_dispatch` loại `fe-updated` vào repo Backend (cần PAT fine-grained có quyền `Contents: write` trên repo Backend, lưu ở secret của repo FE). Chưa có thì chạy tay: Actions → CD → Run workflow.

Deploy tay (khi CD hỏng), trên VPS:

```bash
cd sevent
git fetch origin && git checkout --detach origin/main
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
docker image prune -f
```

`migrate` và `db-init` chạy lại mỗi lần `up`: migration mới được áp, migration đã áp thì bỏ qua.

Quay lại bản cũ: lấy 2 tag ở tóm tắt của lần CD tốt gần nhất, trên VPS `git checkout --detach <sha>` rồi `echo <token GHCR> | ./deploy/deploy.sh <sha> <user> <fe-sha>`. Migration không tự gỡ: bản cũ phải chạy được với schema mới, nếu không thì phải khôi phục DB từ bản sao lưu.

## 6. Xử lý sự cố

| Hiện tượng | Xem |
|---|---|
| `/health` trả `503 Unhealthy` | `docker compose ... logs db db-init api`: DB chưa lên, sai `APP_DB_PASSWORD`, hoặc `db-init` lỗi |
| Workflow CD đỏ ở bước deploy | Log job `deploy`; sai `VPS_KNOWN_HOSTS`/`VPS_SSH_KEY`, hoặc `VPS_USER` không thuộc nhóm `docker` |
| `migrate` hoặc `db-init` exit ≠ 0 | `docker compose ... logs migrate db-init` |
| Không có HTTPS | DNS chưa trỏ đúng IP, cổng 80/443 bị chặn; `docker compose ... logs caddy` |
| SQL Server tự tắt | VPS thiếu RAM (< 2 GB) |

## 7. Sao lưu và khôi phục DB (#98)

`deploy/backup-db.sh` (chạy trên VPS, trong thư mục repo): `BACKUP DATABASE ... WITH CHECKSUM`, kiểm tra bằng `RESTORE VERIFYONLY`, chép file ra `backups/` (đã nằm trong `.gitignore`, `.dockerignore`), giữ 14 bản mới nhất (`KEEP=<n>` để đổi).

```bash
./deploy/backup-db.sh
# Hằng ngày lúc 02:00 UTC (crontab -e của user deploy):
0 2 * * * cd ~/sevent && ./deploy/backup-db.sh >> ~/sevent-backup.log 2>&1
```

Bản sao lưu nằm trên cùng VPS thì mất VPS là mất luôn: trước mỗi mốc (M2, nộp bài) và sau khi seed, chép 1 bản về máy khác:

```bash
scp '<VPS_USER>@<VPS_HOST>:sevent/backups/sevent-*.bak' ./    # chạy trên máy cá nhân
```

File `.bak` chứa toàn bộ dữ liệu (email, hash mật khẩu): không commit, không đưa lên chỗ công khai.

Khôi phục (ghi đè toàn bộ DB, script hỏi xác nhận bằng tên DB): kiểm tra file bằng `RESTORE VERIFYONLY` khi `api` còn chạy (file hỏng thì dừng, không đụng gì), dừng `api`, `RESTORE ... WITH REPLACE`, chạy lại `db-init` để gắn login `sevent_app` với user trong DB (cần khi khôi phục sang VPS khác), chạy lại `api`. Lỗi sau khi đã dừng `api` thì script vẫn mở lại DB (`MULTI_USER`) và chạy lại `api`; nếu `RESTORE` hỏng giữa chừng, DB có thể ở trạng thái `RESTORING` (dữ liệu cũ đã bị ghi đè): chạy lại script với một file `.bak` tốt.

```bash
./deploy/restore-db.sh backups/sevent-20261220-020000Z.bak
```

Thử khôi phục ít nhất 1 lần trước khi nộp (vd trên máy local bằng `compose.yaml` + `compose.prod.yaml`, `SITE_ADDRESS=:80`), không đợi tới lúc cần.

## 8. Kiểm tra trước khi nộp (M3)

Cả nhóm cùng chạy trên URL thật, không dùng localhost (NFR-02):

- [ ] Workflow CD lần cuối xanh cả 3 job; `/health` trả `Healthy`; Swagger mở được và có nút Authorize (NFR-03).
- [ ] Đăng nhập được bằng tài khoản demo của cả 5 role (NFR-08).
- [ ] Kịch bản demo end-to-end (`srs/00-overview.md` mục 8): Participant đăng ký phiên trên FE → Organiser thấy dashboard tăng 1 → nhập 1 file XML lỗi (bị từ chối, DB không đổi) rồi 1 file hợp lệ (dashboard tăng tương ứng).
- [ ] Quy tắc biên: phiên `capacity = 2`, người thứ 3 vào danh sách chờ, người thứ 2 hủy thì người thứ 3 tự lên `Confirmed` (BR-22, BR-23).
- [ ] Đã sao lưu sau khi demo xong và chép 1 bản về máy khác (mục 7).
