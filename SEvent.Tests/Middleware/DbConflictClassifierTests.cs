using SEvent.Middleware;

namespace SEvent.Tests.Middleware;

public class DbConflictClassifierTests
{
    [Theory]
    [InlineData(2601, "Cannot insert duplicate key row in object 'dbo.users' with unique index 'ix_users_email'.", "Dữ liệu bị trùng.")]
    [InlineData(2627, "Violation of PRIMARY KEY constraint 'pk_event_staff'.", "Dữ liệu bị trùng.")]
    [InlineData(547, "The DELETE statement conflicted with the REFERENCE constraint \"fk_events_categories_category_id\".", "Dữ liệu đang được sử dụng, không xóa được.")]
    public void ConflictTitle_DuplicateOrInUse_Returns409Title(int number, string message, string expected)
    {
        Assert.Equal(expected, DbConflictClassifier.ConflictTitle(number, message));
    }

    [Theory]
    [InlineData(547, "The INSERT statement conflicted with the FOREIGN KEY constraint \"fk_events_categories_category_id\".")]
    [InlineData(547, "The INSERT statement conflicted with the CHECK constraint \"ck_events_dates\".")]
    [InlineData(1205, "Transaction was deadlocked.")]
    public void ConflictTitle_MissingReferenceCheckOrOther_ReturnsNull(int number, string message)
    {
        Assert.Null(DbConflictClassifier.ConflictTitle(number, message));
    }
}
