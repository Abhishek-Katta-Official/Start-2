using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserAccount : AuditableEntity
{
    private UserAccount()
    {
    }

    public string PhoneNumber { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public UserAccountStatus Status { get; private set; }

    public DateTimeOffset? LastSignInOn { get; private set; }

    public bool IsLocked => Status == UserAccountStatus.Locked;

    public static UserAccount Register(string phoneNumber) => new()
    {
        PhoneNumber = phoneNumber,
        Role = UserRole.Member,
        Status = UserAccountStatus.Active
    };

    public void EnsureCanSignIn()
    {
        if (IsLocked)
        {
            throw new BusinessRuleException("identity.locked", "This account is locked. Contact support.");
        }
    }

    public void RecordSignIn(DateTimeOffset signedInOn) => LastSignInOn = signedInOn;

    public void Lock() => Status = UserAccountStatus.Locked;

    public void ChangeStatus(UserAccountStatus status) => Status = status;

    public void ChangeRole(UserRole role) => Role = role;

    public void EnsureNotSelf(Guid actorUserId)
    {
        if (actorUserId == Id)
        {
            throw new BusinessRuleException("identity.self_change", "You can’t change your own role or status.");
        }
    }
}
