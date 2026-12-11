# Deploy SEvent lên VPS

Nền tảng đã chốt ngày 11/12/2026 (Đạo, #94): **1 VPS Linux chạy `docker compose`**. Cả SQL Server, API và FE chạy trên cùng VPS, Caddy cấp HTTPS và gom FE với API vào 1 domain (NFR-02). Tự deploy khi merge `main` thuộc #96.

```
Internet ──443──▶ caddy ─┬─ /api/*, /swagger, /openapi/*, /health ─▶ api:8080 ──▶ db:1433 (SQL Server)
                         └─ còn lại ─────────────────────────────────▶ fe:3000 (React Router SSR)
```

| File | Vai trò |
|---|---|
| `compose.yaml` | SQL Server, migration (EF Core bundle), API. Dùng cả khi chạy local |
| `compose.prod.yaml` | Thêm khi deploy: FE, Caddy, login DB riêng cho API, `restart`, không mở cổng DB/API ra ngoài |
| `deploy/Caddyfile` | Định tuyến theo đường dẫn, HTTPS tự động |
| `deploy/db-init.sql` | Tạo login `sevent_app` chỉ có `db_datareader` + `db_datawriter`; API không dùng `sa` |
| `.env.prod.example` | Mẫu biến môi trường; trên VPS copy thành `.env` |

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

## 5. Cập nhật bản mới (tay, trước khi có CD #96)

```bash
cd sevent
git pull --ff-only
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
docker image prune -f
```

`migrate` và `db-init` chạy lại mỗi lần `up`: migration mới được áp, migration đã áp thì bỏ qua.

## 6. Xử lý sự cố

| Hiện tượng | Xem |
|---|---|
| `/health` trả `503 Unhealthy` | `docker compose ... logs db db-init api`: DB chưa lên, sai `APP_DB_PASSWORD`, hoặc `db-init` lỗi |
| `migrate` hoặc `db-init` exit ≠ 0 | `docker compose ... logs migrate db-init` |
| Không có HTTPS | DNS chưa trỏ đúng IP, cổng 80/443 bị chặn; `docker compose ... logs caddy` |
| SQL Server tự tắt | VPS thiếu RAM (< 2 GB) |

Sao lưu DB trước khi nộp: #98.
