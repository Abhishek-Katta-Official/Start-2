namespace Matrimony.Verification.Domain.Rules;

public static class VerificationPolicy
{
    public const int MaximumEvidenceFiles = 5;

    public const long MaximumEvidenceBytes = 10 * 1024 * 1024;

    public const int MaximumRequestsPerWindow = 5;

    public static readonly TimeSpan RequestWindow = TimeSpan.FromDays(30);

    public static readonly TimeSpan EvidenceRetention = TimeSpan.FromDays(30);

    public static readonly TimeSpan AppealWindow = TimeSpan.FromDays(30);

    public static readonly TimeSpan RenewalWindow = TimeSpan.FromDays(30);

    public static readonly TimeSpan ReviewHold = TimeSpan.FromHours(24);
}
