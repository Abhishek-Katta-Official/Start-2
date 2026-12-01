using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileCompletion
{
    public static IReadOnlyList<ProfileSection> ListCompletedSections(MemberProfile profile) =>
        ListSectionStates(profile).Where(state => state.IsComplete).Select(state => state.Section).ToList();

    public static int CalculatePercent(MemberProfile profile) =>
        (int)Math.Round(ListCompletedSections(profile).Count * 100.0 / Enum.GetValues<ProfileSection>().Length);

    public static IReadOnlyList<string> ListMissingMandatoryFields(MemberProfile profile) =>
        [.. profile.Basic.ListMissingMandatoryFields(), .. profile.Personal.ListMissingMandatoryFields(), .. profile.Lifestyle.ListMissingMandatoryFields()];

    private static (ProfileSection Section, bool IsComplete)[] ListSectionStates(MemberProfile profile) =>
    [
        (ProfileSection.Basic, profile.Basic.IsComplete),
        (ProfileSection.Personal, profile.Personal.IsComplete),
        (ProfileSection.Family, profile.Family.IsComplete),
        (ProfileSection.Career, profile.Career.IsComplete),
        (ProfileSection.Lifestyle, profile.Lifestyle.IsComplete),
        (ProfileSection.Contact, profile.Contact.IsComplete),
    ];
}
