using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Rules;

public static class InvitationRules
{
    public static string NormalizeEmail(string? email) =>
        (email ?? string.Empty).Trim().ToLowerInvariant() is var normalized && normalized.Length <= 254 && TenantDetailsRules.IsValidEmail(normalized)
            ? normalized
            : throw new BusinessRuleException("tenant.invitation_email_invalid", "Enter a valid e-mail address for the invitation.");

    public static bool AcceptsInvitations(BureauTenant? tenant) => tenant is not null && tenant.Status is not (BureauTenantStatus.ClosurePending or BureauTenantStatus.Closed);

    public static void EnsureAcceptsInvitations(BureauTenant tenant)
    {
        if (!AcceptsInvitations(tenant)) throw TenantErrors.Closed();
    }
}
