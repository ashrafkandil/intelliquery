using System.Threading.Tasks;

namespace IntelliQuery.Contracts.Repositories;

/// <summary>
/// Connection record repository: holds provider key, secret reference, approved catalog version and capability profile — never raw credentials in plans/logs.
/// Separate internal metadata persistence from external analytics connectivity per architecture guide.
/// </summary>
public interface IConnectionRepository
{
    Task<int> CountConnectionsAsync();
    Task<string?> GetConnectionString(string connectionId);
    Task<Dictionary<string, string>> GetConnectionsMetadataAsync();
}

/// <summary>
/// Catalog repository for dataset and metric definitions.
/// Version the catalog per architecture guide.
/// </summary>
public interface ICatalogRepository
{
    Task<List<DatasetDefinition>> GetDatasetsAsync(int? version = null);
    Task<MetricDefinition> GetMetricAsync(string name, int? version = null);
}

/// <summary>
/// Query plan repository: stores approved intent, display config, catalog version.
/// Repland reauthorize on execution per architecture guide.
/// </summary>
public interface IQueryPlanRepository
{
    Task<QueryPlan?> GetPlanAsync(string planId);
    Task<QueryPlan> CreateAsync(QueryPlan plan);
    Task<List<QueryRun>> GetHistoryAsync(string userId, int pageIndex = 0, int pageSize = 20);
}

/// <summary>
/// Audit repository for query provenance tracking.
/// </summary>
public interface IAuditRepository
{
    Task LogExecutionAsync(string planId, string userId, DateTime timestamp, string provider, bool success);
}
