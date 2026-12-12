using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserAccount : AuditableEntity, IChangeTracked
{
    private UserAccount()
    {
    }

    public Guid PublicId { get; private set; } = Guid.NewGuid();

    public string? DisplayName { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? Email { get; private set; }

    public UserRole Role { get; private set; }

    public UserAccountStatus Status { get; private set; }

    public bool IsEmailVerified { get; private set; }

    public bool IsPhoneVerified { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    public DateTimeOffset? LastSignInOn { get; private set; }

    public DateTimeOffset? LastActiveOn { get; private set; }

    public DateTimeOffset? PasswordChangedOn { get; private set; }

    public string? StatusReason { get; private set; }

    public bool IsLocked => Status == UserAccountStatus.Locked;

    Guid IChangeTracked.HistorySubjectUserId => Id;

    public static UserAccount Register(string phoneNumber) => new()
    {
        PhoneNumber = phoneNumber,
        IsPhoneVerified = true,
        Role = UserRole.Member,
        Status = UserAccountStatus.Active
    };

    public static UserAccount RegisterPending(string? displayName, string? email, string? phoneNumber) => new()
    {
        DisplayName = displayName?.Trim(),
        Email = email,
        PhoneNumber = phoneNumber,
        Role = UserRole.Member,
        Status = UserAccountStatus.Registered
    };

    public void EnsureCanSignIn(DateTimeOffset now)
    {
        ReleaseExpiredLock(now);
        if (Status == UserAccountStatus.Locked)
        {
            throw IdentityErrors.Locked(LockedUntil ?? now);
        }

        if (Status != UserAccountStatus.Active)
        {
            throw IdentityErrors.InvalidCredentials();
        }
    }

    public void EnsureCanSignIn() => EnsureCanSignIn(DateTimeOffset.UtcNow);

    public bool CanSignInNow(DateTimeOffset now)
    {
        ReleaseExpiredLock(now);
        return Status == UserAccountStatus.Active;
    }

    public bool CanStaySignedIn(DateTimeOffset now) => Status == UserAccountStatus.Active || (Status == UserAccountStatus.Locked && LockedUntil <= now);

    public void RecordSignIn(DateTimeOffset signedInOn)
    {
        LastSignInOn = signedInOn;
        LastActiveOn = signedInOn;
        FailedLoginCount = 0;
        LockedUntil = null;
    }

    public void RecordActivity(DateTimeOffset now) =>
        LastActiveOn = UserActivityRules.ShouldRecord(LastActiveOn, now) ? now : LastActiveOn;

    public void RecordFailedSignIn(DateTimeOffset now, AccountLockoutPolicy policy)
    {
        FailedLoginCount += 1;
        if (FailedLoginCount >= policy.MaximumFailedAttempts && Status == UserAccountStatus.Active)
        {
            Status = UserAccountStatus.Locked;
            LockedUntil = now.Add(policy.LockoutDuration);
            StatusReason = "Too many failed sign-in attempts";
        }
    }

    public void Lock() => Apply(AccountAction.Lock, "Locked by an administrator");

    public void Apply(AccountAction action, string? reason)
    {
        Status = AccountStatusRules.Apply(Status, action);
        StatusReason = reason?.Trim();
        FailedLoginCount = Status == UserAccountStatus.Active ? 0 : FailedLoginCount;
        LockedUntil = Status == UserAccountStatus.Locked ? LockedUntil : null;
    }

    public void ChangeStatus(UserAccountStatus status) => Status = status;

    public void ChangeRole(UserRole role) => Role = role;

    public void ChangeDisplayName(string? displayName) => DisplayName = displayName?.Trim() is { Length: > 0 } name ? name : null;

    public void MarkContactVerified(ContactType type, string normalizedValue)
    {
        if (Status == UserAccountStatus.Registered)
        {
            Status = UserAccountStatus.Active;
        }

        IsEmailVerified |= type == ContactType.Email;
        IsPhoneVerified |= type == ContactType.Phone;
        Email = type == ContactType.Email ? Email ?? normalizedValue : Email;
        PhoneNumber = type == ContactType.Phone ? PhoneNumber ?? normalizedValue : PhoneNumber;
    }

    public void UsePrimaryContact(ContactType type, string normalizedValue)
    {
        Email = type == ContactType.Email ? normalizedValue : Email;
        PhoneNumber = type == ContactType.Phone ? normalizedValue : PhoneNumber;
    }

    public void RecordPasswordChange(DateTimeOffset now) => PasswordChangedOn = now;

    public void EnsureNotSelf(Guid actorUserId)
    {
        if (actorUserId == Id)
        {
            throw new BusinessRuleException("identity.self_change", "You can’t change your own role or status.");
        }
    }

    private void ReleaseExpiredLock(DateTimeOffset now)
    {
        if (Status == UserAccountStatus.Locked && LockedUntil is { } until && until <= now)
        {
            Apply(AccountAction.Unlock, null);
        }
    }
}
