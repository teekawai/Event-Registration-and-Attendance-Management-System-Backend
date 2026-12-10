# AI tool register – Tuấn

Phần của Tuấn, tách khỏi [`01-ai-tool-register.md`](01-ai-tool-register.md) để không xung đột khi nhiều người ghi song song. Cùng cột với file chung.

| ID và ngày | Người và công cụ | Giai đoạn và mục đích | Prompt và quyết định | Kiểm chứng và commit |
|---|---|---|---|---|
| AI-TUAN-001 · 07/12 | Tuấn · Claude Code | Quy trình: kế hoạch làm các issue chỉ gán cho Tuấn (#82–#86, #100–#104) | [P01–P02](03-prompt-log/tuan/2026-12-07-claude-code.md#p01) · **Accepted** | Đối chiếu `doc/plan.md` và danh sách issue trên GitHub |
| AI-TUAN-002 · 07/12 | Tuấn · Claude Code | Review: PR #118 (Common H4) | [P03–P04](03-prompt-log/tuan/2026-12-07-claude-code.md#p03) · **Modified**: AI đề xuất kết luận Comment; Tuấn chọn Approve | AI đọc diff, đối chiếu #117; **không** chạy build/test (dựa vào CI xanh). Review trên #118 |
| AI-TUAN-003 · 07/12 | Tuấn · Claude Code | Công cụ: bật plugin dotnet-agent-kit cho project | [P05](03-prompt-log/tuan/2026-12-07-claude-code.md#p05) · **Accepted** | `/reload-plugins` nạp 81 skill. File gitignore, không commit |
| AI-TUAN-004 · 07/12 | Tuấn · Claude Code | Quy trình: `/spec` cho phần việc sắp làm | [P06](03-prompt-log/tuan/2026-12-07-claude-code.md#p06) · **Rejected**: Tuấn từ chối câu hỏi, chuyển sang làm thẳng #82 theo `/contribute` | — |
| AI-TUAN-005 · 07/12 | Tuấn · Claude Code | Backend: API sự kiện #16–#22 (FR-AD-06/07, FR-OR-01/02, FR-PA-02/03; BR-10…16) | [P07–P10](03-prompt-log/tuan/2026-12-07-claude-code.md#p07) · **Accepted** (chờ review) | 25 test theo tiêu chí chấp nhận; tổng 58/58; coverage 91.5%. PR nhánh `feat/82-events-api` |
| AI-TUAN-014 · 10/12 | Tuấn · Claude Code | Backend: rà việc còn thiếu, đưa API phiên #23–#26 (AI-TUAN-011) lên `main` và chạy thử trên SQL Server | [P01–P06](03-prompt-log/tuan/2026-12-10-claude-code-2.md#p01) · **Accepted** | Test 206/206; compose SQL Server 2022 + seed: 19/19 ca #23–#26; coverage dòng 94.41% → 94.08%. Nhánh `feat/82-sessions-api` |
