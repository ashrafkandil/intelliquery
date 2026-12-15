using System;
using Microsoft.EntityFrameworkCore;
using IntelliQuery.Contracts.Models;

namespace IntelliQuery.Persistence;

/// <summary>
/// EF Core DbContext for internal metadata persistence (C# owns persistence per architecture guide).
/// Separate domain/application contracts from infrastructure. PostgreSQL is first production-capable adapter.
/// </summary>
public class EfCoreContext : DbContext
{
    public DbSet<ConnectionRecord> Connections { get; set; }
    public DbSet<DatasetDefinition> Datasets { get; set; }
    public DbSet<MetricDefinition> Metrics { get; set; }

    public EfCoreContext(DbContextOptions<EfCoreContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PostgreSQL type mappings per architecture guide: UUID, UTC instant, decimal precision, JSON
        modelBuilder.Entity<ConnectionRecord>(eb =>
        {
            eb.ToTable("Connections");
            eb.HasKey(c => c.Id);
            eb.Property(c => c.Id).ValueGeneratedOnAdd();
            eb.Property(c => c.ProviderKey).HasMaxLength(50);
        });

        modelBuilder.Entity<DatasetDefinition>(eb =>
        {
            eb.ToTable("Datasets");
            eb.HasKey(d => d.Id);
            eb.Property(d => d.CatalogVersion).HasPrecision(10, 0);
        });

        modelBuilder.Entity<MetricDefinition>(eb =>
        {
            eb.ToTable("Metrics");
            eb.HasKey(m => m.Name);
        });
    }
}
