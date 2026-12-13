# Prompt log – Tuấn – 13/12/2026 – Claude Code (Claude Opus 5.5), phiên 2

Nguyên văn prompt của người dùng trong phiên, theo thứ tự. Câu trả lời cho câu hỏi của AI (chọn phương án) cũng là prompt. Cột "AI làm" tóm tắt; chi tiết ở [`../../02-progress-timeline-tuan.md`](../../02-progress-timeline-tuan.md).

| # | Prompt (nguyên văn) | AI làm | ID |
|---|---|---|---|
| <a id="p01"></a>P01 | `/fix-pr những pr của t` | Tra #168, #169: đã approve, CI xanh, thread đã trả lời; báo không còn việc phải sửa | AI-TUAN-029 |
| <a id="p02"></a>P02 | (dán) `Thành phần    Nội dung cần có`<br>`AI Tool Register    Danh sách công cụ AI đã sử dụng`<br>`Progress Timeline    Nhật ký tiến trình sử dụng AI theo thời gian`<br>`Complete Prompt Log    Toàn bộ prompt đã gửi cho AI`<br>`Output Evaluation    Đánh giá kết quả AI trả về`<br>`Human Verification Record    Ghi nhận việc con người kiểm tra kết quả`<br>`Contribution Map    Phân chia đóng góp của từng thành viên`<br>`Reflection    Nhận xét, bài học rút ra từ việc sử dụng AI`<br>`Ngoài ra:`<br>`- Phải có ít nhất 3 trường hợp AI đề xuất nhưng nhóm đã chỉnh sửa hoặc từ chối.`<br>`- Không được cung cấp mật khẩu, API Key, dữ liệu cá nhân hoặc thông tin bảo mật cho AI.`<br>`- Mọi kết quả AI tạo ra phải được sinh viên kiểm tra và xác nhận.`<br>`đây là yêu cầu của thầy khi t đọc kỹ về cách viết AI usage` | Đối chiếu `AI-Usage/` trên `main` với từng yêu cầu; nêu chỗ thiếu | AI-TUAN-030 |
| <a id="p03"></a>P03 | `m quét ở những chỗ nào` | Nêu rõ phạm vi: 6 mẫu, chỉ `AI-Usage/` trên `main`; liệt kê chỗ chưa quét | AI-TUAN-030 |
| <a id="p04"></a>P04 | `cái chỗ human verification ở chỗ nào thế` | Liệt kê file:dòng các dòng "Chưa"; sửa số 34 thành 30 | AI-TUAN-030 |
| <a id="p05"></a>P05 | `t review hết rồi, file chung là file nào` | Trả lời file chung; tra review của Tuấn trên PR của Đạo; hỏi đã đọc code chưa | AI-TUAN-030 |
| <a id="p06"></a>P06 | `t có đọc hết rồi, do các pr trước t quên chưa cập nhật lại thôi, dòng của đạo thì kệ` | Cập nhật human verification các dòng của Tuấn; ghi AI-Usage | AI-TUAN-031 |
