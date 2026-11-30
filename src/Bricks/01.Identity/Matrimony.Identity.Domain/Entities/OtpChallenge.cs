using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class OtpChallenge : AuditableEntity
{
    public const int MaximumFailedAttempts = 5;

    private OtpChallenge()
    {
    }

    public string PhoneNumber { get; private set; } = string.Empty;

    public string CodeHash { get; private set; } = string.Empty;

    public DateTimeOffset ExpiresOn { get; private set; }

    public int FailedAttempts { get; private set; }

    public DateTimeOffset? ConsumedOn { get; private set; }

    public int RemainingAttempts => Math.Max(0, MaximumFailedAttempts - FailedAttempts);

    public static OtpChallenge Issue(Guid id, string phoneNumber, string codeHash, DateTimeOffset expiresOn) => new()
    {
        Id = id,
        PhoneNumber = phoneNumber,
        CodeHash = codeHash,
        ExpiresOn = expiresOn
    };

    public bool IsUsable(DateTimeOffset now) => ConsumedOn is null && now < ExpiresOn && FailedAttempts < MaximumFailedAttempts;

    public void RegisterFailedAttempt() => FailedAttempts += 1;

    public void Consume(DateTimeOffset now) => ConsumedOn = now;
}
