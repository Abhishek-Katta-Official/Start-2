namespace Matrimony.Tenant.DTOs.Requests;

public sealed record CreateTenantRequest(
    string Code,
    string TenantType,
    string LegalName,
    string DisplayName,
    string City,
    string CountryCode,
    string DefaultCurrency,
    string DefaultTimeZone,
    string DefaultCulture,
    string? PrimaryContactName,
    string? PrimaryContactEmail,
    string? PrimaryContactPhone,
    string? RegistrationReference,
    string OwnerEmail,
    string? DefaultBranchName,
    string? IdempotencyKey);
