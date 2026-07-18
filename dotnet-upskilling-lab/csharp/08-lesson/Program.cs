// 08 - LINQ
var tickets = new List<Ticket>
{
    new(1, "Bug", "Open", "High"),
    new(2, "Feature", "Closed", "Medium")
};

var high = tickets
    .Where(t => t.Priority == "High")
    .Select(t => t.Title)
    .ToList();

Console.WriteLine(string.Join(", ", high));
