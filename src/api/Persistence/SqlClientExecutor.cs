using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using IntelliQuery.Contracts.Interfaces;
using IntelliQuery.Contracts.Models;

namespace IntelliQuery.Persistence;

/// <summary>
/// SQL Server execution adapter for reference implementation (next milestone).
/// Provider registration extension: Select provider at startup via Persistence:Provider.
/// </summary>
public class SqlClientExecutor : IReadOnlyQueryExecutor, IDatabaseCapabilities
{
    public string ProviderName => "SQLServer";
    public bool SupportsRowLevelSecurity => false;
    public bool SupportsSearchIndexing => true;
    public bool SupportsVectorStore => false;

    private readonly SqlConnection _conn;

    public SqlClientExecutor(string connectionString)
    {
        _conn = new SqlConnection(connectionString);
    }

    public Task<QueryRunResult> ExecuteAsync(QueryPlan plan, Dictionary<string, object> parameters)
    {
        // SQL Server security policies differ from PostgreSQL — test direct credentials, pooled session reset, tenant isolation per architecture guide.
        throw new NotImplementedException("SQL Server adapter pending Milestone 2");
    }
}

/// <summary>
/// Outbox pattern for cross-store consistency (not distributed transactions per architecture guide).
/// </summary>
public class Outbox<T> where T : class
{
    private readonly SqlConnection _conn;
    public Outbox(SqlConnection conn) => _conn = conn;

    public Task<T?> ReadAsync(Guid outboxId) => throw new NotImplementedException();
}
