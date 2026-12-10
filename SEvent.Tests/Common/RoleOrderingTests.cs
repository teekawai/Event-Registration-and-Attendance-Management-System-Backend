using SEvent.Entities;

namespace SEvent.Tests.Common;

/// <summary>A1: một thứ tự role cho token, /auth/me và danh sách người dùng.</summary>
public class RoleOrderingTests
{
    [Fact]
    public void InDisplayOrder_AlphabeticalWithDuplicates_ReturnsEnumOrderDistinct()
    {
        // Thứ tự bảng chữ cái là thứ tự SQL Server trả về khi role lưu dạng chuỗi
        Role[] fromDb = [Role.Participant, Role.Speaker, Role.Staff, Role.Staff];

        Assert.Equal([Role.Staff, Role.Speaker, Role.Participant], fromDb.InDisplayOrder());
    }
}
