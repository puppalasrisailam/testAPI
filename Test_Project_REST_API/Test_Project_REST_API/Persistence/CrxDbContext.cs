using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using Test_Project_REST_API.Entities;

namespace Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for BusinessLogs only (schema: crx_data).
/// </summary>
public class CrxDbContext : DbContext
{
    public CrxDbContext(DbContextOptions<CrxDbContext> options) : base(options) { }

    public DbSet<BusinessLog> BusinessLogs => Set<BusinessLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<BusinessLog>().ToTable("BusinessLogs", schema: "crx_data");
        b.Entity<BusinessLog>().HasIndex(l => l.CorrelationId);
        b.Entity<BusinessLog>().HasIndex(l => l.OperationTimestamp);
    }
}
