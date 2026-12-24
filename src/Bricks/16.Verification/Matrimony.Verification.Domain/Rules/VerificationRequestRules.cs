using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationRequestRules
{
    public static bool CanRequest(IEnumerable<VerificationCase> sameTypeCases, DateTimeOffset now) =>
        !sameTypeCases.Any(item => VerificationLifecycle.IsOpen(item.Status) || (item.IsCurrent(now) && !IsRenewable(item, now)));

    public static void EnsureCanRequest(IReadOnlyList<VerificationCase> sameTypeCases, DateTimeOffset now)
    {
        if (sameTypeCases.Any(item => VerificationLifecycle.IsOpen(item.Status))) throw VerificationErrors.Conflict("You already have an open request for this check.");
        if (sameTypeCases.Any(item => item.IsCurrent(now) && !IsRenewable(item, now))) throw VerificationErrors.Conflict("This detail is already checked.");
        if (sameTypeCases.Count(item => item.RequestedOn > now - VerificationPolicy.RequestWindow) >= VerificationPolicy.MaximumRequestsPerWindow) throw VerificationErrors.Invalid("too_many_requests", "You have asked for this check several times this month. Try again later.");
    }

    public static void EnsureConsent(bool hasConsent, string? policyVersion, string currentVersion)
    {
        if (!hasConsent) throw VerificationErrors.Invalid("consent_required", "Agree to how your document is used before you continue.");
        if (policyVersion != currentVersion) throw VerificationErrors.Conflict("The wording of this check changed. Read it again before you agree.");
    }

    private static bool IsRenewable(VerificationCase item, DateTimeOffset now) =>
        item.Status == VerificationCaseStatus.Verified && item.ValidUntil is { } validUntil && validUntil - now <= VerificationPolicy.RenewalWindow;
}
