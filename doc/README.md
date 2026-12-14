# Tài liệu SEvent

Thứ tự nên đọc khi mới vào dự án:

1. [`srs/00-overview.md`](srs/00-overview.md) – phạm vi (làm / không làm), vai trò, thuật ngữ, yêu cầu phi chức năng, ma trận quyền, luồng end-to-end, **danh sách use case**.
2. [`srs/01-business-rules.md`](srs/01-business-rules.md) – mọi quy tắc nghiệp vụ `BR-xx`, sơ đồ trạng thái, công thức KPI.
3. [`srs/use-cases/`](srs/use-cases/) – mỗi chức năng `FR-xx-nn` 1 file: actor, luồng, lỗi, dữ liệu, giao diện, API, tiêu chí chấp nhận.
4. [`api-contract.md`](api-contract.md) – danh sách endpoint (method, path, mô tả ngắn).
   - [`postman/`](postman/) – Postman collection cho mọi endpoint, environment local, cách chạy.
5. [`database/`](database/) – `sevent_schema.sql` và ERD (`sevent_erd.drawio`).
6. [`CONTRIBUTING.md`](CONTRIBUTING.md) – quy ước code, git, PR, test, ghi nhận AI.
   - [`deploy.md`](deploy.md) – deploy lên VPS bằng `docker compose`, kiểm tra sau deploy.
7. [`plan.md`](plan.md) – mốc thời gian, ai làm use case nào, hàng rào chung, CI/CD, peer feedback.

```
doc/
├── README.md               ← file này
├── srs/
│   ├── 00-overview.md      ← toàn bộ phần chung
│   ├── 01-business-rules.md
│   ├── report-spec.md      ← công thức báo cáo, ví dụ tính tay, SQL đối chiếu
│   └── use-cases/          ← FR-CM-01-dang-nhap.md, FR-OR-14-nhap-xml.md, …
├── api-contract.md
├── database/
├── postman/                ← collection theo nhóm endpoint + README cách chạy
├── CONTRIBUTING.md
├── deploy.md               ← deploy lên VPS
└── plan.md               ← kế hoạch 3 tuần và phân công
```

Phân công và kế hoạch 3 tuần: [`plan.md`](plan.md) (bản gốc; repo FE giữ bản sao ở `docs/plan.md`).

Quy ước: tên file use case = mã FR + tên chức năng tiếng Việt không dấu, gạch ngang. Sửa tài liệu qua Pull Request như code.
