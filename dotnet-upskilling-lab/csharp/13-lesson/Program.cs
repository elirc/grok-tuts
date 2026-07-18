// 13 - DI concepts (conceptual in console)
public interface ITicketService { }

public class TicketService : ITicketService { }

// In real .NET app:
// builder.Services.AddScoped<ITicketService, TicketService>();
