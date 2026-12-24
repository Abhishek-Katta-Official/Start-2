namespace Matrimony.Verification.Domain.Values;

public sealed record VerificationTypeDefinition(
    string Code,
    string Title,
    string BadgeLabel,
    string Purpose,
    string ScopeStatement,
    string ConsentText,
    IReadOnlyList<string> AcceptedEvidence,
    int? ValidityMonths,
    bool IsEnabled)
{
    public const string PolicyVersion = "1.0";

    public const string ManualMethod = "Document checked by a reviewer";

    public DateTimeOffset? ValidUntil(DateTimeOffset verifiedOn) => ValidityMonths is { } months ? verifiedOn.AddMonths(months) : null;
}
