# Prompt log – Đạo – 13/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `tiếp tục với các pr` | Nhánh `docs/81-json-samples` có 3 commit chưa push: `/create-pr` (rebase lên `main`, đối chiếu mã lỗi/thông báo/link trong mẫu với code, đưa ghi chú BR-04 ở FR-CM-05 về mục API, format/build/test), nháp tiêu đề + mô tả | AI-DAO-048, 049 |
| <a id="p02"></a>P02 | `ok push và tạo pr đi` | Push, tạo PR #170, gắn label, theo dõi CI | AI-DAO-049 |
| <a id="p03"></a>P03 | `fix các pr đã có và review-pr 168 169` | `/fix-pr` cho #157, #158, #159, #160, #162, #163: đọc 7 thread của Tuấn, đọc code, đề xuất bảng xử lý; hỏi Đạo | AI-DAO-050 |
| <a id="p04"></a>P04 | Trả lời 2 câu hỏi: `Mở 2 issue (Recommended)`, `phân tích thêm cho tôi` | Phân tích sâu từng thread; đổi đề xuất #158 (giữ câu mô tả, chạy thử xem có vào log), chi tiết hóa #160 (build FE theo SHA cố định, bỏ qua build API khi `fe-updated` nếu image đã có), #163 (VERIFYONLY trước khi dừng api) | AI-DAO-050 |
| <a id="p05"></a>P05 | `Làm đủ như phân tích (Recommended)` | Sửa trong worktree riêng, merge `main` vào 6 nhánh, merge #160 vào #163; test tạm xác nhận log health; mô phỏng `restore-db.sh` bằng `docker` giả (phát hiện thiếu `set -E`); CI local 6 nhánh; nháp trả lời | AI-DAO-050 |
| <a id="p06"></a>P06 | `Push và trả lời (Recommended)` | Push 6 nhánh, mở FE#25 và #171, trả lời 7 thread, request review Tuấn, sửa mô tả #160, #163; `/review-pr` #168, #169 (worktree, gộp `main`, CI local, kiểm tra conflict với nhánh đang mở), nháp review | AI-DAO-050, 051 |
| <a id="p07"></a>P07 | `approve cả 2 và đăng comment đi` | Đính chính câu "đã kiểm tra CI" chưa đúng ở tin trước, kiểm tra CI thật; đăng Approve #168, #169 kèm comment; dọn worktree; ghi AI-Usage (phát hiện trùng ID, chuyển mục khỏi #170) | AI-DAO-051, 052 |
| <a id="p08"></a>P08 | `resolve pr rồi merge vào cho mình` | Đọc PR #170: CI xanh, 1 thread của Tuấn hỏi cặp FE đã đồng ý H6 chưa; hỏi Đạo | AI-DAO-053 |
| <a id="p09"></a>P09 | Trả lời câu hỏi: `FE đã đồng ý` | Ghi người chốt và ngày ghi nhận vào dòng H6 `plan.md` (3d2b40d), push, trả lời và resolve thread, chờ CI xanh, Squash and merge #170, xóa nhánh | AI-DAO-053 |
| <a id="p10"></a>P10 | `ghi ai usage` | `/ai-usage`: ghi AI-DAO-053, 054 | AI-DAO-054 |
