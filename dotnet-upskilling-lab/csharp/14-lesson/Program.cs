// 14 - EF Core (example model)
public class AppDbContext : DbContext
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
}
