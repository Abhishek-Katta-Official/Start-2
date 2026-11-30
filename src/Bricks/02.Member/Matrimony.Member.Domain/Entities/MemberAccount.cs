using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberAccount : Entity
{
    private MemberAccount()
    {
    }

    public MemberAccountStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static MemberAccount Create() => new()
    {
        Status = MemberAccountStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = MemberAccountStatus.Active;

    public void Archive() => Status = MemberAccountStatus.Archived;
}
