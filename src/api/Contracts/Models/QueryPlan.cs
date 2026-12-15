using System;

namespace IntelliQuery.Contracts.Models;

/// <summary>
/// Query plan: normalized SQL + parameters bound to connection, user, tenant, catalog version, policy version.
/// Bind plan to connection provider, user, tenant, catalog version, policy version and expiry — revalidate before execution.
/// </summary>
public record QueryPlan(
    string Id,
    string UserId,
    string TenantId,
    int CatalogVersion,
    string NormalizedSql,
    Dictionary<string, object> TypedParameters,
    string PolicyVerdict,
    DateTime Expiry);

/// <summary>
/// Query run: execution result with status, duration, row_count, truncated flag.
/// Avoid raw sensitive result logging per architecture guide.
/// </summary>
public record QueryRun(
    string PlanId,
    Status Status,
    int DurationMs,
    int RowCount,
    bool Truncated,
    string? ErrorCode = null);

public enum Status
{
    Success,
    Failed,
    Truncated,
    PolicyDenied
}
