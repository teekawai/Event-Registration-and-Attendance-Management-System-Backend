using SEvent.Common.Codes;

namespace SEvent.Tests.Common;

public class ActivationCodeHasherTests
{
    [Fact]
    public void Hash_Code_UsesLowWorkFactorAndVerifies()
    {
        var hash = ActivationCodeHasher.Hash("ABCD2345");

        // #181: work factor 4 để nhập XML nhiều email mới không làm đầy CPU
        Assert.StartsWith("$2a$04$", hash, StringComparison.Ordinal);
        Assert.True(BCrypt.Net.BCrypt.Verify("ABCD2345", hash));
        Assert.False(BCrypt.Net.BCrypt.Verify("ABCD2346", hash));
    }
}
