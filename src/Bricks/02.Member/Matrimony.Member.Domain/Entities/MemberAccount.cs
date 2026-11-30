using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberAccount : AuditableEntity
{
    private MemberAccount()
    {
    }

    public MemberAccountStatus Status { get; private set; }

    public static MemberAccount Create() => new()
    {
        Status = MemberAccountStatus.Pending
    };

    public void Activate() => Status = MemberAccountStatus.Active;

    public void Archive() => Status = MemberAccountStatus.Archived;
}
