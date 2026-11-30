using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class MemberProfile : AuditableEntity
{
    private MemberProfile()
    {
    }

    public MemberProfileStatus Status { get; private set; }

    public static MemberProfile Create() => new()
    {
        Status = MemberProfileStatus.Pending
    };

    public void Activate() => Status = MemberProfileStatus.Active;

    public void Archive() => Status = MemberProfileStatus.Archived;
}
