using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserAccount : Entity
{
    private UserAccount()
    {
    }

    public UserAccountStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static UserAccount Create() => new()
    {
        Status = UserAccountStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = UserAccountStatus.Active;

    public void Archive() => Status = UserAccountStatus.Archived;
}
