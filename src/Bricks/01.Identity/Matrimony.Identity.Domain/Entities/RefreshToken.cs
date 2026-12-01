using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class RefreshToken : AuditableEntity
{
    private RefreshToken()
    {
    }

    public Guid UserId { get; private set; }

    public Guid SessionId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? RevokedOn { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }

    public string? CreatedByIp { get; private set; }

    public string? RevokedByIp { get; private set; }

    public static RefreshToken Issue(UserSession session, string tokenHash, DateTimeOffset expiresOn, string? ipAddress) => new()
    {
        UserId = session.UserId,
        SessionId = session.Id,
        TokenHash = tokenHash,
        ExpiresOn = expiresOn,
        CreatedByIp = ipAddress
    };

    public bool IsUsable(DateTimeOffset now) => RevokedOn is null && ReplacedByTokenId is null && now < ExpiresOn;

    public bool IsReused => ReplacedByTokenId is not null;

    public void RotateTo(RefreshToken replacement, DateTimeOffset now, string? ipAddress)
    {
        ReplacedByTokenId = replacement.Id;
        Revoke(now, ipAddress);
    }

    public void Revoke(DateTimeOffset now, string? ipAddress)
    {
        RevokedOn ??= now;
        RevokedByIp ??= ipAddress;
    }
}
