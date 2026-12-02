using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileManagedByRule
{
    public static ProfileManagedBy For(ProfileActor actor) => actor.Editor switch
    {
        ProfileEditor.Staff => ProfileManagedBy.Matchmaker,
        ProfileEditor.Delegate => ProfileManagedBy.Family,
        _ => ProfileManagedBy.Member,
    };
}
