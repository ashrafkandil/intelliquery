using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IntelliQuery.Contracts.Repositories;
using IntelliQuery.Contracts.Models;

namespace IntelliQuery.Dependencies.Repositories;

/// <summary>
/// Catalog repository for dataset and metric definitions. Version the catalog per architecture guide.
/// </summary>
public class CatalogRepository : ICatalogRepository
{
    private readonly EfCoreContext _context;

    public CatalogRepository(EfCoreContext context) => _context = context;

    public Task<List<DatasetDefinition>> GetDatasetsAsync(int? version = null) =>
        version.HasValue
            ? _context.Datasets.Where(d => d.CatalogVersion == version.Value).ToListAsync()
            : _context.Datasets.ToListAsync();

    public Task<MetricDefinition> GetMetricAsync(string name, int? version = null) =>
        version.HasValue
            ? _context.Metrics.Where(m => m.Name == name && m.CatalogVersion == version.Value).FirstOrDefaultAsync()
            : _context.Metrics.FirstOrDefaultAsync(m => m.Name == name);
}
