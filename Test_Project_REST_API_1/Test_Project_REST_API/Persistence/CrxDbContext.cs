using Domain.Entities;

public class CrxDbContext
{
    public CrxDbContext(DbContextOptions<CrxDbContext> options) : base(options) { }

    public DbSet<BusinessLog> BusinessLogs => Set<BusinessLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {


        b.Entity<BusinessLog>().HasIndex(l => l.CorrelationId);
    }
}
