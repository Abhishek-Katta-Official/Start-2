using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserSession : AuditableEntity
{
    private UserSession()
    {
    }

    public Guid UserId { get; private set; }

    public Guid PublicId { get; private set; } = Guid.NewGuid();

    public string? DeviceName { get; private set; }

    public DeviceType DeviceType { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public DateTimeOffset StartedOn { get; private set; }

    public DateTimeOffset LastActivityOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? RevokedOn { get; private set; }

    public string? RevocationReason { get; private set; }

    public static UserSession Start(Guid userId, SessionDevice device, DateTimeOffset now, TimeSpan lifetime) => new()
    {
        UserId = userId,
        DeviceName = device.Name,
        DeviceType = device.Type,
        IpAddress = device.IpAddress,
        UserAgent = device.UserAgent,
        StartedOn = now,
        LastActivityOn = now,
        ExpiresOn = now.Add(lifetime)
    };

    public bool IsActive(DateTimeOffset now) => RevokedOn is null && now < ExpiresOn;

    public void Touch(DateTimeOffset now) => LastActivityOn = now;

    public void Revoke(DateTimeOffset now, string reason)
    {
        RevokedOn ??= now;
        RevocationReason ??= reason;
    }
}
