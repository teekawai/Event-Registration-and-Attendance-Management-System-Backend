# AI tool register – Tuấn

Phần của Tuấn, tách khỏi [`01-ai-tool-register.md`](01-ai-tool-register.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| ID và ngày | Người và công cụ | Giai đoạn và mục đích | Prompt và quyết định | Kiểm chứng và commit |
|---|---|---|---|---|
| AI-TUAN-001 · 07/12 | Tuấn · Claude Code | Quy trình: kế hoạch làm các issue chỉ gán cho Tuấn (#82–#86, #100–#104) | [P01–P02](03-prompt-log/tuan/2026-12-07-claude-code.md#p01) · **Accepted** | Đối chiếu `doc/plan.md` và danh sách issue trên GitHub |
| AI-TUAN-002 · 07/12 | Tuấn · Claude Code | Review: PR #118 (Common H4) | [P03–P04](03-prompt-log/tuan/2026-12-07-claude-code.md#p03) · **Modified**: AI đề xuất kết luận Comment; Tuấn chọn Approve | AI đọc diff, đối chiếu #117; **không** chạy build/test (dựa vào CI xanh). Review trên #118 |
| AI-TUAN-003 · 07/12 | Tuấn · Claude Code | Công cụ: bật plugin dotnet-agent-kit cho project | [P05](03-prompt-log/tuan/2026-12-07-claude-code.md#p05) · **Accepted** | `/reload-plugins` nạp 81 skill. File gitignore, không commit |
| AI-TUAN-004 · 07/12 | Tuấn · Claude Code | Quy trình: `/spec` cho phần việc sắp làm | [P06](03-prompt-log/tuan/2026-12-07-claude-code.md#p06) · **Rejected**: Tuấn từ chối câu hỏi, chuyển sang làm thẳng #82 theo `/contribute` | — |
| AI-TUAN-005 · 07/12 | Tuấn · Claude Code | Backend: API sự kiện #16–#22 (FR-AD-06/07, FR-OR-01/02, FR-PA-02/03; BR-10…16) | [P07–P10](03-prompt-log/tuan/2026-12-07-claude-code.md#p07) · **Accepted** (chờ review) | 25 test theo tiêu chí chấp nhận; tổng 58/58; coverage 91.5%. PR nhánh `feat/82-events-api` |
| AI-TUAN-010 · 10/12 | Tuấn · Claude Code | Process: rà issue/PR còn lại, trả lời Đạo trên #127/#132, merge #133, giải conflict #127 | [P01–P05, P10–P13, P16–P18](03-prompt-log/tuan/2026-12-10-claude-code.md#p01) · **Rejected** (một phần): AI đề xuất tự mở PR sửa NU1903, Tuấn giao cho Đạo | #133 CI xanh rồi squash merge `9772f21`; #127 merge `main` (`dc47bb5`), 99/99 test local; CI #127 đỏ vì NU1903 từ `main` |
| AI-TUAN-011 · 10/12 | Tuấn · Claude Code | Backend: FR-OR-03 quản lý phiên (#23–#26), phần 2 của #82 | [P06–P09](03-prompt-log/tuan/2026-12-10-claude-code.md#p06) · **Accepted**; mã lỗi địa điểm đã xóa do Tuấn chốt (404) | Tuấn đọc code; 139/139 test (InMemory); chưa chạy SQL Server; nhánh local `feat/82-sessions-api` chưa push |
| AI-TUAN-012 · 10/12 | Tuấn · Claude Code | Reports: API báo cáo #53–#56 (#86) | [P13–P15, P19](03-prompt-log/tuan/2026-12-10-claude-code.md#p13) · **Accepted**; cấu trúc XML và trường drill-down do Tuấn chọn | Tuấn đọc code; 89/89 test, coverage dòng 93.3%; chạy thật SQL Server 2022 khớp ví dụ tính tay report-spec mục 7. PR của #86 |
| AI-TUAN-013 · 10/12 | Tuấn · Claude Code | Documentation: ghi AI-Usage cho AI-TUAN-010…012 | [P20](03-prompt-log/tuan/2026-12-10-claude-code.md#p20) · **Accepted** | `grep` dữ liệu nhạy cảm; CI |
