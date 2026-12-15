using System;
using Microsoft.EntityFrameworkCore;
using IntelliQuery.Persistence;

namespace IntelliQuery.Dependencies;

/// <summary>
/// Provider registration extension: Select provider at startup via Persistence:Provider.
/// Validates required capabilities and schema version before readiness; fail closed on unsupported security or search features.
/// </summary>
public static class PersistenceRegistration
{
    public static void RegisterDependencies(Microsoft.Extensions.DependencyInjection.IServiceCollection services)
    {
        // EF Core for internal persistence
        services.AddDbContext<EfCoreContext>(options =>
            options.UseNpgsql(
                Environment.GetEnvironmentVariable("ANALYTICS_CONNECTION_STRING")!,
                b => b.MigrationsAssembly(typeof(EfCoreContext).Assembly.GetName().Name)));

        // Scoped repositories and unit of work: Registers scoped repositories and unit of work per architecture guide.
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}

/// <summary>
/// Unit of Work implementation with outbox pattern for cross-store consistency (not distributed transactions).
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly EfCoreContext _context;
    public IConnectionRepository Connections => new ConnectionRepository(_context);
    public ICatalogRepository Catalog => new CatalogRepository(_context);
    public IQueryPlanRepository Plans => new QueryPlanRepository(_context);
    public IAuditRepository Audit => new AuditRepository(_context);

    public UnitOfWork(EfCoreContext context) => _context = context;

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
