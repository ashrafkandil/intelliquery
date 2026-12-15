using System;

namespace IntelliQuery.Contracts.Models;

/// <summary>
/// Connection record for external analytics connectivity.
/// Holds provider key, secret reference, approved catalog version and capability profile.
/// Never store raw credentials in plans or logs per architecture guide.
/// </summary>
public record ConnectionRecord(
    string Id,
    string ProviderKey,       // e.g., "PostgreSQL", "SQLServer"
    string SecretReference,   // Reference to vault/stored secret, never raw
    int CatalogVersion,
    bool SupportsRowLevelSecurity,
    bool SupportsSearchIndexing,
    string? CapabilityProfile = null);
