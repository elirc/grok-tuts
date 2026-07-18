using System.Collections.Generic;
using System.Linq;

namespace Practice.CollectionsLinq;

public static class TicketQueries
{
    public static IEnumerable<Ticket> GetHighPriorityOpen(IEnumerable<Ticket> tickets) =>
        tickets.Where(t => t.Priority == "High" && t.Status == "Open");

    public static Dictionary<string, int> CountByStatus(IEnumerable<Ticket> tickets) =>
        tickets.GroupBy(t => t.Status)
               .ToDictionary(g => g.Key, g => g.Count());

    public static IEnumerable<string> GetTitlesWithHoursOver(IEnumerable<Ticket> tickets, decimal threshold) =>
        tickets.Where(t => t.EstimatedHours.HasValue && t.EstimatedHours > threshold)
               .Select(t => t.Title);

    public static decimal TotalEstimatedHours(IEnumerable<Ticket> tickets) =>
        tickets.Sum(t => t.EstimatedHours ?? 0);

    // ===== Greatly expanded .NET drills =====
    public static IEnumerable<Ticket> GetByAssignee(IEnumerable<Ticket> tickets, int? assigneeId) =>
        tickets.Where(t => assigneeId == null || t.AssigneeId == assigneeId); // assuming added prop

    public static Dictionary<string, List<Ticket>> GroupByPriority(IEnumerable<Ticket> tickets) =>
        tickets.GroupBy(t => t.Priority).ToDictionary(g => g.Key, g => g.ToList());

    public static IEnumerable<string> GetOverdueTitles(IEnumerable<Ticket> tickets, DateTime now) =>
        tickets.Where(t => t.DueDate < now && t.Status != "Closed").Select(t => t.Title);

    public static int CountOpenHigh(IEnumerable<Ticket> tickets) =>
        tickets.Count(t => t.Status == "Open" && t.Priority == "High");

    public static List<Ticket> Paginate(IEnumerable<Ticket> tickets, int page, int size) =>
        tickets.Skip((page-1)*size).Take(size).ToList();

    public static double AverageResolutionHours(IEnumerable<Ticket> tickets) =>
        tickets.Where(t => t.ResolutionHours.HasValue).Average(t => t.ResolutionHours!.Value);

    public static IEnumerable<Ticket> SearchByTitle(IEnumerable<Ticket> tickets, string term) =>
        tickets.Where(t => t.Title.Contains(term, StringComparison.OrdinalIgnoreCase));
}
