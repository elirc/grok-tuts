using Xunit;
using Practice.Async;

public class AsyncTests
{
    [Fact]
    public async Task GetMany_Works()
    {
        var svc = new TicketService();
        var result = await svc.GetManyAsync(new[] {1,2});
        Assert.Equal(2, result.Count);
    }
}
