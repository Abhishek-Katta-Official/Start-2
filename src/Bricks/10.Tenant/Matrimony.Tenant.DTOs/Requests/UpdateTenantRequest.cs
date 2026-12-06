namespace Matrimony.Tenant.DTOs.Requests;

public sealed record UpdateTenantRequest(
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
    string? ExpectedVersion);
