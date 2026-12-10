# Prompt log – Đạo – 10/12/2026 – Claude Code (Claude Opus 5.5)

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline.md`](../../02-progress-timeline.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `cái nào merge được thì merge đi, review và làm tiếp` | Liệt kê PR mở; squash merge #119 (đã approve, CI xanh); bắt đầu kiểm tra các PR còn lại | AI-DAO-022 |
| <a id="p02"></a>P02 | `dùng skill đã có` | Chuyển sang skill `/review-pr`: đọc lại thread vòng trước, commit sửa, gộp thử với `main`, build/test; soạn nháp review Approve cho #127, #132, #134–#137; phát hiện `NU1903` | AI-DAO-022 |
| <a id="p03"></a>P03 | `ok tạo pr nâng đi, còn các phần lại tiếp tục` | Đăng 6 review Approve; tạo issue #139, ghim `Microsoft.Bcl.Cryptography` 10.0.16 (`/create-pr`); ghi AI-Usage | AI-DAO-022, 023, 024 |
| <a id="p04"></a>P04 | `còn phần nào có thể làm tiếp không, làm tiếp đi` | Dọn worktree `wt-119`; #140 đã được merge sẵn; chọn #89, làm PR API loại sự kiện (FR-AD-04), rồi PR API địa điểm (FR-AD-05) | AI-DAO-025, 026 |
