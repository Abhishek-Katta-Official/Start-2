using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserContact : AuditableEntity
{
    private UserContact()
    {
    }

    public Guid UserId { get; private set; }

    public ContactType ContactType { get; private set; }

    public string? CountryCode { get; private set; }

    public string ContactValue { get; private set; } = string.Empty;

    public string NormalizedValue { get; private set; } = string.Empty;

    public bool IsPrimary { get; private set; }

    public bool IsVerified { get; private set; }

    public DateTimeOffset? VerifiedOn { get; private set; }

    public bool IsLoginEnabled { get; private set; } = true;

    public bool IsActive { get; private set; } = true;

    public static UserContact Add(Guid userId, ContactType type, string value, string normalizedValue, bool isPrimary) => new()
    {
        UserId = userId,
        ContactType = type,
        CountryCode = type == ContactType.Phone ? "+91" : null,
        ContactValue = value.Trim(),
        NormalizedValue = normalizedValue,
        IsPrimary = isPrimary
    };

    public static UserContact AddVerified(Guid userId, ContactType type, string normalizedValue, DateTimeOffset now)
    {
        var contact = Add(userId, type, normalizedValue, normalizedValue, true);
        contact.Verify(now);
        return contact;
    }

    public void Verify(DateTimeOffset now)
    {
        IsVerified = true;
        VerifiedOn = now;
    }

    public void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;

    public void Deactivate()
    {
        IsActive = false;
        IsPrimary = false;
        IsLoginEnabled = false;
    }
}
