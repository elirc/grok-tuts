// 10 - Records
public record Ticket(int Id, string Title, string Status);

var t1 = new Ticket(1, "Bug", "Open");
var t2 = t1 with { Status = "InProgress" };

Console.WriteLine(t2);
