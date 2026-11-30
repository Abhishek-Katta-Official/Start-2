using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserAccount : AuditableEntity
{
    private UserAccount()
    {
    }

    public UserAccountStatus Status { get; private set; }

    public static UserAccount Create() => new()
    {
        Status = UserAccountStatus.Pending
    };

    public void Activate() => Status = UserAccountStatus.Active;

    public void Archive() => Status = UserAccountStatus.Archived;
}
