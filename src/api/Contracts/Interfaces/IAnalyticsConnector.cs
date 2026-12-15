using System;
using System.Threading.Tasks;

namespace IntelliQuery.Contracts.Interfaces;

/// <summary>
/// Defines the contract for database providers (PostgreSQL, SQL Server, MySQL, Oracle).
/// Separates domain contracts from infrastructure per architecture guide.
/// </summary>
public interface IDatabaseCapabilities
{
    string ProviderName { get; }
    bool SupportsRowLevelSecurity { get; }
    bool SupportsSearchIndexing { get; }
    bool SupportsVectorStore { get; }
}

/// <summary>
/// Base interface for analytics connectors. Separates external connectivity from internal persistence.
/// Holds provider key, catalog version, capability profile — never raw credentials in plans/logs.
/// </summary>
public interface IAnalyticsConnector : IDatabaseCapabilities
{
    string ConnectionString { get; }
    Task<bool> IsReadyAsync();
    Task<ISchemaDiscovery> GetSchemaAsync();
}

/// <summary>
/// Schema discovery for catalog and metrics definitions.
/// Provider-specific Dapper/ADO.NET operations per architecture guide.
/// </summary>
public interface ISchemaDiscovery
{
    Task<List<DatasetDefinition>> GetDatasetsAsync(string? filter = null);
    Task<Dictionary<string, ColumnDefinition>> GetColumnsAsync(string datasetId);
    Task<Dictionary<string, MetricDefinition>> GetMetricsAsync();
}

/// <summary>
/// SQL dialect compiler for intent-to-SQL conversion.
/// Supports PostgreSQL initially; SQL Server added next per milestone 2.
/// </summary>
public interface ISqlDialectCompiler
{
    string Dialect { get; }
    Task<string> CompileAsync(QueryPlan plan, Dictionary<string, object> parameters);
    void ValidateAst(string sql);
}

/// <summary>
/// Query policy validator: AST checks as defense-in-depth (not sandbox).
/// Rejects DDL/DML, unsafe CTEs, system catalogs, locking.
/// </summary>
public interface IQueryPolicyValidator
{
    Task<QueryPolicyVerdict> ValidateAsync(string sql, string userId);
}

/// <summary>
/// Query result executor with read-only transaction, RLS, timeout, row cap.
/// Executes using restricted role and approved view semantics.
/// </summary>
public interface IReadOnlyQueryExecutor
{
    Task<QueryRunResult> ExecuteAsync(QueryPlan plan, Dictionary<string, object> parameters);
}

/// <summary>
/// Query policy verdict from validation.
/// </summary>
public record QueryPolicyVerdict(
    bool Allowed,
    string? Reason,
    string? Warning);

/// <summary>
/// Query run result with provenance and truncation info.
/// Avoids logging sensitive data per architecture guide.
/// </summary>
public record QueryRunResult(
    string PlanId,
    bool Truncated,
    int RowCount,
    TimeSpan Duration,
    string? ErrorCode = null);
