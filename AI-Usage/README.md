# AI-Usage – SEvent (Nhóm 4)

Hồ sơ theo **mục III "Mandatory AI use documentation"** của Project objective:

> Submit an AI-Usage folder containing an AI tool register, chronological progress timeline, complete prompt log, output evaluation, human verification record, contribution map, and reflection. The final report must include at least three cases where an AI suggestion was modified or rejected. Do not disclose passwords, API keys, personal data, or confidential information to AI services.

| # | Mục đề yêu cầu | File | Mẫu |
|---|---|---|---|
| 1 | AI tool register | [`01-ai-tool-register.md`](01-ai-tool-register.md) | Mục VII: ID and date · Member and AI tool · Phase and purpose · Prompt reference and decision · Verification and commit |
| 2 | Chronological progress timeline | [`02-progress-timeline.md`](02-progress-timeline.md) | Mục VIII: Initial state → AI action → AI output → Human evaluation → Decision → Implementation → Verification → Reflection |
| 3 | Complete prompt log | [`03-prompt-log/<người>/`](03-prompt-log/) | Nguyên văn mọi prompt, theo người và phiên |
| 4 | Output evaluation | [`04-output-evaluation.md`](04-output-evaluation.md) | Output của AI đúng/sai ở đâu, rủi ro gì |
| 5 | Human verification record | [`05-human-verification.md`](05-human-verification.md) | Ai kiểm tra gì, bằng cách nào, kết quả, bằng chứng |
| 6 | Contribution map | [`06-contribution-map.md`](06-contribution-map.md) | Phần nào AI hỗ trợ, ai chịu trách nhiệm |
| 7 | Reflection | [`07-reflection.md`](07-reflection.md) | Mỗi thành viên tự viết |
| — | ≥ 3 trường hợp AI bị sửa/từ chối (cho báo cáo cuối kỳ) | [`08-modified-or-rejected-cases.md`](08-modified-or-rejected-cases.md) | Tổng hợp từ các mục trên |

## Quy ước ghi

- Phần của Tuấn nằm trong file riêng cùng tên thêm `-tuan` (`01-ai-tool-register-tuan.md`, `02-progress-timeline-tuan.md`, `04-…`, `05-…`, `06-…`, `08-…-tuan.md`) để không xung đột khi ghi song song; prompt log vẫn ở `03-prompt-log/tuan/`.
- **ID** theo người để không trùng khi nhiều người ghi song song: `AI-TUAN-001`, `AI-DAO-001`, `AI-HIEN-001`, `AI-KHAI-001`. Một ID xuất hiện ở mọi file liên quan.
- **Decision** dùng đúng từ của đề: register (mục VII) `Accepted` / `Modified` / `Rejected` / `Learning only`; timeline (mục VIII) có thêm `Deferred`.
- **Verification** ghi việc cụ thể người đã làm (chạy test/CI, đối chiếu BR, review PR…) kèm link PR/commit; việc chưa kiểm chứng ghi rõ "chưa".
- **Không** đưa vào prompt hay các file này: mật khẩu, `Jwt:Key`, chuỗi kết nối, email hay dữ liệu cá nhân thật.
- Ghi trong ngày, cùng PR với phần việc AI hỗ trợ hoặc PR riêng `docs(ai): ...`. Phần reflection mỗi người tự viết, không nhờ AI viết thay.
