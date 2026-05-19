using Xunit;
using BankTeller.Server.Services;

public class TransferServiceTests
{
    [Fact]
    public void Transfer_Valid_ReturnsTrue()
    {
        var t = new TransferService();
        Assert.True(t.Transfer("A001", "B001", 500m));
    }

    [Fact]
    public void Transfer_Insufficient_ReturnsFalse()
    {
        var t = new TransferService();
        Assert.False(t.Transfer("A001", "B001", 2_000_000m));
    }
}