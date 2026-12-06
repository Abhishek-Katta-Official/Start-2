using System.Text.RegularExpressions;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.Domain.Rules;

public static partial class TenantDetailsRules
{
    public static TenantDetails Normalize(TenantDetails details) => details with
    {
        LegalName = details.LegalName.Trim(),
        DisplayName = details.DisplayName.Trim(),
        City = details.City.Trim(),
        CountryCode = details.CountryCode.Trim().ToUpperInvariant(),
        DefaultCurrency = details.DefaultCurrency.Trim().ToUpperInvariant(),
        DefaultTimeZone = details.DefaultTimeZone.Trim(),
        DefaultCulture = details.DefaultCulture.Trim(),
        PrimaryContactName = Optional(details.PrimaryContactName),
        PrimaryContactEmail = Optional(details.PrimaryContactEmail)?.ToLowerInvariant(),
        PrimaryContactPhone = Optional(details.PrimaryContactPhone),
        RegistrationReference = Optional(details.RegistrationReference)
    };

    public static IReadOnlyList<string> FindProblems(TenantDetails details) =>
        new (bool IsValid, string Problem)[]
        {
            (Length(details.LegalName, 2, 200), "Legal name is required (up to 200 characters)."),
            (Length(details.DisplayName, 2, 150), "Display name is required (up to 150 characters)."),
            (Length(details.City, 2, 100), "City is required (up to 100 characters)."),
            (CountryPattern().IsMatch(details.CountryCode), "Country must be a two-letter ISO code, such as IN."),
            (CurrencyPattern().IsMatch(details.DefaultCurrency), "Currency must be a three-letter ISO code, such as INR."),
            (TimeZonePattern().IsMatch(details.DefaultTimeZone), "Time zone must be an IANA name, such as Asia/Kolkata."),
            (CulturePattern().IsMatch(details.DefaultCulture), "Culture must look like en-IN."),
            (details.PrimaryContactEmail is null || EmailPattern().IsMatch(details.PrimaryContactEmail), "Primary contact e-mail is not valid."),
            ((details.PrimaryContactPhone?.Length ?? 0) <= 20, "Primary contact phone is too long."),
            ((details.RegistrationReference?.Length ?? 0) <= 100, "Registration reference is too long."),
        }.Where(check => !check.IsValid).Select(check => check.Problem).ToList();

    public static TenantDetails Validate(TenantDetails details)
    {
        var normalized = Normalize(details);
        var problems = FindProblems(normalized);
        return problems.Count > 0 ? throw TenantErrors.DetailsInvalid(problems) : normalized;
    }

    public static IReadOnlyList<string> ListChangedFields(TenantDetails before, TenantDetails after) =>
        typeof(TenantDetails).GetProperties()
            .Where(property => !Equals(property.GetValue(before), property.GetValue(after)))
            .Select(property => property.Name)
            .ToList();

    public static bool IsValidEmail(string value) => EmailPattern().IsMatch(value);

    private static bool Length(string value, int minimum, int maximum) => value.Length >= minimum && value.Length <= maximum;

    private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    [GeneratedRegex("^[A-Z]{2}$")]
    private static partial Regex CountryPattern();

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex CurrencyPattern();

    [GeneratedRegex("^(UTC|[A-Za-z]+(/[A-Za-z0-9_+-]+)+)$")]
    private static partial Regex TimeZonePattern();

    [GeneratedRegex("^[a-z]{2,3}(-[A-Z]{2})?$")]
    private static partial Regex CulturePattern();

    [GeneratedRegex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")]
    private static partial Regex EmailPattern();
}
