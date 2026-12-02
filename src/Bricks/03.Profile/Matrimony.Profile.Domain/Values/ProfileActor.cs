using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileActor(Guid UserId, ProfileEditor Editor)
{
    public bool IsStaff => Editor == ProfileEditor.Staff;

    public ProfileChangeType ChangeType => Editor switch
    {
        ProfileEditor.Staff => ProfileChangeType.StaffEdit,
        ProfileEditor.Delegate => ProfileChangeType.DelegateEdit,
        _ => ProfileChangeType.MemberEdit,
    };
}
