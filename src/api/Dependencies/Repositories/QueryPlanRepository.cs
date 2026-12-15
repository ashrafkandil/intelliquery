using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IntelliQuery.Contracts.Models;

namespace IntelliQuery.Dependencies.Repositories;

/// <summary>
/// Query plan repository: stores approved intent, display config, catalog version. Repland reauthorize on execution per architecture guide.
/// </summary>
public class QueryPlanRepository : IQueryPlanRepository
{
    private readonly EfCoreContext _context;

    public QueryPlanRepository(EfCoreContext context) => _context = context;

    public Task<QueryPlan?> GetPlanAsync(string planId) => _context.QueryPlans.FindAsync(planId);

    public Task<QueryPlan> CreateAsync(QueryPlan plan)
    {
        // Bind plan to connection provider, user, tenant, catalog version, policy version and expiry — revalidate before execution.
        _context.QueryPlans.Add(plan);
        return Task.FromResult(plan);
    }

    public Task<List<QueryRun>> GetHistoryAsync(string userId, int pageIndex = 0, int pageSize = 20) => throw new NotImplementedException();
}
