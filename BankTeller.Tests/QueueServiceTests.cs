using Xunit;
using BankTeller.Server.Services;

namespace BankTeller.Tests;

public class QueueServiceTests
{
    [Fact]
    public void GetNextNumber_ReturnsSequential()
    {
        var q = new QueueService();
        Assert.Equal(1, q.GetNextNumber());
        Assert.Equal(2, q.GetNextNumber());
    }

    [Fact]
    public void CallNext_ReturnsAndRemoves()
    {
        var q = new QueueService();
        q.GetNextNumber();
        q.GetNextNumber();
        Assert.Equal(1, q.CallNext());
        Assert.Equal(2, q.CallNext());
        Assert.Null(q.CallNext());
    }
}