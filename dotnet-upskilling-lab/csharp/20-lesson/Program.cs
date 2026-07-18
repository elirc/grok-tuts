// 20 - Options pattern
public class TicketOptions
{
    public int MaxTicketsPerUser { get; set; } = 10;
}

// builder.Services.Configure<TicketOptions>(builder.Configuration.GetSection("Tickets"));
