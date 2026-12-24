using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationActionRules
{
    public const string AddEvidence = "AddEvidence";

    public const string Submit = "Submit";

    public const string Withdraw = "Withdraw";

    public const string Appeal = "Appeal";

    public static IReadOnlyList<string> ListFor(VerificationCase item, int evidenceCount, DateTimeOffset now) => new[]
    {
        item.Status == VerificationCaseStatus.EvidencePending ? AddEvidence : null,
        item.Status == VerificationCaseStatus.EvidencePending && evidenceCount > 0 ? Submit : null,
        VerificationLifecycle.CanMove(item.Status, VerificationCaseStatus.Withdrawn) ? Withdraw : null,
        item.CanAppeal(now) ? Appeal : null,
    }.OfType<string>().ToList();
}
