# Prompt log – Đạo – 11/12/2026 – Claude Code (Claude Opus 5.5), phần #94

Cùng phiên với [`2026-12-11-claude-code.md`](2026-12-11-claude-code.md) (P01–P02), tách file vì phần này nằm ở PR khác. Nguyên văn prompt của người dùng, theo thứ tự; câu trả lời cho câu hỏi của AI cũng là prompt. Chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p03"></a>P03 | `ok push và tạo pr đi` | Push `docs/99-postman-auth`, mở PR #157, theo dõi CI (xanh) | AI-DAO-040 |
| <a id="p04"></a>P04 | `làm tiếp #94 docker deploy đi` | Đọc #94, `Dockerfile`/`compose.yaml` (#120), Dockerfile FE; thấy nền tảng chưa chốt, chưa có `/health`; hỏi nền tảng và hạ tầng | AI-DAO-042, 043 |
| <a id="p05"></a>P05 | Trả lời 2 câu hỏi: `VPS + docker compose (Recommended)`, `Chưa có, làm phần cấu hình trước` | PR `/health` (check kết nối DB, 2 test, ghi contract); PR compose cho VPS: `compose.prod.yaml` (FE build từ repo FE, Caddy HTTPS, login `sevent_app` quyền đọc/ghi, không mở cổng DB/API), `deploy/`, `.env.prod.example`, `doc/deploy.md`, ghi quyết định nền tảng vào `plan.md`, NFR-02, CONTRIBUTING, CLAUDE.md | AI-DAO-042, 043 |
| <a id="p06"></a>P06 | `ok` | Push `feat/94-health-endpoint`, `chore/94-vps-compose`, mở #158, #159, link chéo, theo dõi CI (xanh) | AI-DAO-042, 043 |
| <a id="p07"></a>P07 | `tiếp đi` | Làm #96 + #97: `cd.yml` (build image API/migrator/FE lên GHCR, SSH deploy, kiểm tra `/health`, Swagger, FE), `deploy/deploy.sh`, tên image trong `compose.prod.yaml`, mục 5 `doc/deploy.md`; xếp chồng trên #159 | AI-DAO-044 |
| <a id="p08"></a>P08 | `ok push rồi làm tiếp #98` | Push `ci/96-cd-deploy`, mở #160; thêm `MSSQL_PID=Express` vào #159 (bản Developer không dùng cho môi trường thật), merge vào #160; làm #98: `backup-db.sh`, `restore-db.sh`, gắn lại login trong `db-init.sql`, `deploy.md` mục 7–8 | AI-DAO-043, 045 |
| <a id="p09"></a>P09 | `máy có docker rồi mà, test thử xem` | Kiểm tra: Docker đã cài nhưng daemon tắt; đề xuất kế hoạch test, nhờ Đạo bật daemon (`sudo`) | AI-DAO-046 |
| <a id="p10"></a>P10 | `ok chạy đi` | Chạy cả stack `compose.yaml` + `compose.prod.yaml` trên máy Đạo: seed, gọi mọi GET bằng 5 role, thử thao tác ghi, quyền `sevent_app`, `/health` (#158), redeploy theo tag, sao lưu/khôi phục; phát hiện `/categories` 500 trên SQL Server, sửa + test; dọn container/volume/image | AI-DAO-046 |
| <a id="p11"></a>P11 | `ok tạo issue rồi push cả 2 đi` | Tạo issue #161, push branch sửa lỗi và #98, mở PR, cập nhật mô tả #158–#160 | AI-DAO-046 |
| <a id="p12"></a>P12 | `ghi ai usage rồi làm tiếp #121` | Ghi AI-Usage tới P11 (đã có trong #163); rà #121 với code/tài liệu trên `main`: cả 5 hướng sửa đã xong qua #118, #122, #124, #125, #130, #146, #147, #149, #152; đánh dấu checklist, comment đối chiếu, đóng issue | AI-DAO-047 |
