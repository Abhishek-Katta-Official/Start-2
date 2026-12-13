using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class RegistrationConsentRules
{
    public const string RegistrationEvidence = "member-registration";

    public const string BackfillEvidence = "member-registration-backfill";

    public static readonly IReadOnlyList<string> ImportEvidence = [RegistrationEvidence, BackfillEvidence];

    private static readonly IReadOnlyDictionary<string, string> PurposesByMemberConsent = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Terms"] = "TERMS",
        ["Privacy"] = "PRIVACY_NOTICE",
        ["Marketing"] = "MARKETING_EMAIL",
    };

    public static string? PurposeFor(string memberConsentType) =>
        PurposesByMemberConsent.TryGetValue(memberConsentType.Trim(), out var purposeCode) ? purposeCode : null;

    public static IReadOnlyList<RegistrationConsentDecision> DecisionsFor(IEnumerable<(string ConsentType, bool IsGranted)> memberConsents) =>
        memberConsents
            .Select(consent => (PurposeCode: PurposeFor(consent.ConsentType), consent.IsGranted))
            .Where(consent => consent.PurposeCode is not null)
            .GroupBy(consent => consent.PurposeCode!)
            .Select(group => new RegistrationConsentDecision(group.Key, group.Last().IsGranted))
            .ToList();

    public static bool CanImport(ConsentPurpose? purpose, RegistrationConsentDecision decision, ConsentCaptureChannel channel, IReadOnlyCollection<ConsentRecord> existing, DateTimeOffset now) =>
        purpose is not null
        && purpose.IsEffectiveOn(now)
        && purpose.ListAllowedChannels().Contains(channel)
        && (decision.IsGranted || !purpose.IsRequired)
        && existing.All(record => record.PurposeCode != purpose.Code);
}
