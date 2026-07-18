using System;
using System.Collections.Generic;
using System.Linq;

namespace Practice.CollectionsLinq;

public static class TicketQueries
{
    public static IEnumerable<Ticket> GetHighPriorityOpen(IEnumerable<Ticket> tickets)
    {
        // TODO
        return Enumerable.Empty<Ticket>();
    }

    public static Dictionary<string, int> CountByStatus(IEnumerable<Ticket> tickets)
    {
        return new();
    }

    public static IEnumerable<string> GetTitlesWithHoursOver(IEnumerable<Ticket> tickets, decimal threshold)
    {
        return Enumerable.Empty<string>();
    }

    public static decimal TotalEstimatedHours(IEnumerable<Ticket> tickets)
    {
        return 0;
    }
}
