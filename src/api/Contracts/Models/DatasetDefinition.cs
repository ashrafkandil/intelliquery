using System;

namespace IntelliQuery.Contracts.Models;

/// <summary>
/// Dataset definition from approved catalog.
/// Admin defines: id, approved_view, field_type, sensitivity, allowed_roles, catalog_version.
/// Version the catalog per architecture guide.
/// </summary>
public record DatasetDefinition(
    string Id,
    string ApprovedView,
    string FieldType,
    string Sensitivity,
    string[] AllowedRoles,
    int CatalogVersion);

/// <summary>
/// Column definition for dataset schema discovery.
/// </summary>
public record ColumnDefinition(
    string Name,
    string DataType,
    string? Description,
    bool IsSensitive,
    string Sensitivity = "internal");

/// <summary>
/// Metric definition with expression template, grain, currency, synonyms.
/// </summary>
public record MetricDefinition(
    string Name,
    string ExpressionTemplate,
    string Grain,
    string? Currency,
    string[] Synonyms);
