using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class VerificationChallenge : AuditableEntity
{
    public const int MaximumAttempts = 5;

    private VerificationChallenge()
    {
    }

    public Guid UserId { get; private set; }

    public Guid? UserContactId { get; private set; }

    public ChallengePurpose Purpose { get; private set; }

    public string Destination { get; private set; } = string.Empty;

    public string CodeHash { get; private set; } = string.Empty;

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? UsedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public static VerificationChallenge Issue(Guid id, Guid userId, Guid? contactId, ChallengePurpose purpose, string maskedDestination, string codeHash, DateTimeOffset expiresOn) => new()
    {
        Id = id,
        UserId = userId,
        UserContactId = contactId,
        Purpose = purpose,
        Destination = maskedDestination,
        CodeHash = codeHash,
        ExpiresOn = expiresOn
    };

    public bool IsUsable(DateTimeOffset now) => UsedOn is null && now < ExpiresOn && AttemptCount < MaximumAttempts;

    public void RegisterFailedAttempt() => AttemptCount += 1;

    public void Use(DateTimeOffset now) => UsedOn = now;

    public void Supersede(DateTimeOffset now) => UsedOn ??= now;
}
