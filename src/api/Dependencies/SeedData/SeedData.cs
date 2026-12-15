using System;
using System.Threading;
using System.Threading.Tasks;
using IntelliQuery.Contracts.Models;
using IntelliQuery.Dependencies.Repositories;

namespace IntelliQuery.Dependencies.SeedData;

/// <summary>
/// Seed synthetic data for two tenants with orders and products.
/// Revenue = sum(quantity * unit_price - discount) for completed orders per architecture guide.
/// </summary>
public static class SeedData
{
    public static async Task SeedAsync(EfCoreContext context, CancellationToken ct = default)
    {
        // Seed Tenant A: TechCorp
        if (!await context.Connections.AnyAsync(ct))
        {
            var tenantAConn = new ConnectionRecord(
                Id: Guid.NewGuid().ToString(),
                ProviderKey: "PostgreSQL",
                SecretReference: "vault://secrets/tenant-a",
                CatalogVersion: 1,
                SupportsRowLevelSecurity: true,
                SupportsSearchIndexing: true);

            context.Connections.Add(tenantAConn);

            // Tenant A Datasets
            context.Datasets.AddRange(
                new DatasetDefinition("orders", "OrdersView", "table", "internal", new[] { "admin", "analyst" }, 1),
                new DatasetDefinition("products", "ProductsView", "table", "internal", new[] { "admin", "analyst" }, 1));

            // Tenant A Metrics
            context.Metrics.AddRange(
                new MetricDefinition(
                    Name: "Revenue",
                    ExpressionTemplate: "SUM(quantity * unit_price - discount)",
                    Grain: "monthly",
                    Currency: "USD",
                    Synonyms: new[] { "total_revenue", "revenue" }));
        }

        await context.SaveChangesAsync(ct);
    }
}
