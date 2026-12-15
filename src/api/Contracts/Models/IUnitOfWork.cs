using System.Threading.Tasks;
using IntelliQuery.Contracts.Repositories;

namespace IntelliQuery.Contracts.Models;

/// <summary>
/// Unit of work: scopes repositories to a single transaction.
/// Registers scoped repositories and unit of work per architecture guide.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IConnectionRepository Connections { get; }
    ICatalogRepository Catalog { get; }
    IQueryPlanRepository Plans { get; }
    IAuditRepository Audit { get; }

    Task<int> SaveChangesAsync();
}
