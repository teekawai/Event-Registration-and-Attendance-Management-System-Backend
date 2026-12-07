namespace SEvent.Middleware;

/// <summary>
/// Lưới an toàn khi service chưa kiểm tra trước khi ghi (CONTRIBUTING mục 7): chỉ lỗi ràng buộc mang nghĩa
/// "trùng" hoặc "đang được dùng" mới thành <c>409</c>. FK trỏ tới id không tồn tại và vi phạm CHECK là lỗi thiếu
/// kiểm tra trong service (use case quy định 404/400 riêng), nên để rơi xuống 500 cho lộ ra khi test.
/// </summary>
public static class DbConflictClassifier
{
    /// <summary>Tiêu đề lỗi 409 cho lỗi SQL Server, hoặc <c>null</c> nếu không phải xung đột.</summary>
    public static string? ConflictTitle(int sqlErrorNumber, string message) => sqlErrorNumber switch
    {
        // 2601/2627: trùng unique index / unique constraint
        2601 or 2627 => "Dữ liệu bị trùng.",
        // 547 khi xóa/sửa bản ghi cha đang được tham chiếu: "... conflicted with the REFERENCE constraint ..."
        547 when message?.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase) == true =>
            "Dữ liệu đang được sử dụng, không xóa được.",
        // 547 còn lại: thêm/sửa với FK không tồn tại ("FOREIGN KEY constraint") hoặc vi phạm "CHECK constraint"
        _ => null,
    };
}
