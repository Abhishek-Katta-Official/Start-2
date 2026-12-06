namespace Matrimony.Tenant.Domain.Rules;

public static class TenantVersionRules
{
    public static string Describe(byte[]? rowVersion) => rowVersion is null ? string.Empty : Convert.ToBase64String(rowVersion);

    public static void EnsureMatches(byte[]? rowVersion, string? expectedVersion)
    {
        if (!string.IsNullOrWhiteSpace(expectedVersion) && expectedVersion.Trim() != Describe(rowVersion)) throw TenantErrors.ConcurrentChange();
    }
}
