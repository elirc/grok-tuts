// 06 - Properties, Indexers, Events
public class Ticket
{
    public string Title { get; init; } = "";
    public int this[int index] => index; // simple indexer example

    private Action<string>? _onStatusChanged;

    public event Action<string>? StatusChanged
    {
        add => _onStatusChanged += value;
        remove => _onStatusChanged -= value;
    }

    public void ChangeStatus(string status)
    {
        _onStatusChanged?.Invoke(status);
    }
}

var t = new Ticket { Title = "Bug" };
t.StatusChanged += s => Console.WriteLine($"Status: {s}");
t.ChangeStatus("In Progress");
