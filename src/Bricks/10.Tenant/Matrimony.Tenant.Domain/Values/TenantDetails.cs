namespace Matrimony.Tenant.Domain.Values;

public sealed record TenantDetails(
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
    string? RegistrationReference);
