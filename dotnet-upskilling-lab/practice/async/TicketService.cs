namespace Practice.Async;

public record Ticket(int Id, string Title);

public class TicketService
{
    public async Task<Ticket> GetAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(10, ct);
        return new Ticket(id, $"Ticket {id}");
    }

    public async Task<List<Ticket>> GetManyAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var tasks = ids.Select(id => GetAsync(id, ct));
        return (await Task.WhenAll(tasks)).ToList();
    }
}
