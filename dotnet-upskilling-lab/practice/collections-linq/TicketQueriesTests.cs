using Xunit;
using Practice.CollectionsLinq;
using System.Collections.Generic;

public class TicketQueriesTests
{
    private readonly List<Ticket> _tickets = new()
    {
        new(1, "Login broken", "Open", "High", 3),
        new(2, "UI glitch", "Open", "Medium", 1.5m),
        new(3, "Export slow", "InProgress", "High", 8),
    };

    [Fact]
    public void GetHighPriorityOpen_ReturnsCorrect()
    {
        var result = TicketQueries.GetHighPriorityOpen(_tickets);
        Assert.Single(result);
        Assert.Equal(1, result.First().Id);
    }

    [Fact]
    public void CountByStatus_Works()
    {
        var counts = TicketQueries.CountByStatus(_tickets);
        Assert.Equal(2, counts["Open"]);
    }

    [Fact]
    public void TotalEstimatedHours_SumsCorrectly()
    {
        var total = TicketQueries.TotalEstimatedHours(_tickets);
        Assert.Equal(12.5m, total);
    }

    [Fact]
    public void ExpandedDrills_Work() {
        var tickets = new List<Ticket> {
            new(1, "Bug", "Open", "High", 3),
            new(2, "UI", "Open", "Medium", 1)
        };
        Assert.Equal(1, Solution.TicketQueries.CountOpenHigh(tickets));
        Assert.NotEmpty(Solution.TicketQueries.GroupByPriority(tickets));
    }
}
