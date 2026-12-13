using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Sections;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Tests;

public static class ProfileTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid Owner = Guid.Parse("00000000-0000-0000-0000-0000000000a1");

    public static readonly Guid Staff = Guid.Parse("00000000-0000-0000-0000-0000000000b1");

    public static ProfileChange MemberChange => new(new ProfileActor(Owner, ProfileEditor.Member), Now);

    public static ProfileChange StaffChange => new(new ProfileActor(Staff, ProfileEditor.Staff), Now);

    public static IReadOnlyList<EffectiveProfileField> DefaultFields => ProfileFieldConfigurationRules.Resolve([]);

    public static BasicDetails CompleteBasic => new("Ravi", "Kumar", Gender.Male, new DateOnly(1995, 5, 10), MaritalStatus.NeverMarried);

    public static PersonalDetails CompletePersonal => new(175, "Telugu", "India", "Telangana", "Hyderabad");

    public static LifestyleDetails CompleteLifestyle => LifestyleDetails.Empty with { Religion = "Hindu", Diet = "Vegetarian" };

    public static MemberProfile NewProfile(Guid? ownerUserId = null) => MemberProfile.Create(ownerUserId ?? Owner, "PRF-000001", ProfileFor.Self, ProfileManagedBy.Member);

    public static MemberProfile CompleteProfile(Guid? ownerUserId = null)
    {
        var profile = NewProfile(ownerUserId);
        profile.UpdateBasic(CompleteBasic, MemberChange);
        profile.UpdatePersonal(CompletePersonal, MemberChange);
        profile.UpdateLifestyle(CompleteLifestyle, MemberChange);
        return profile;
    }

    public static MemberProfile PublishedProfile(Guid? ownerUserId = null)
    {
        var profile = CompleteProfile(ownerUserId);
        profile.Submit([], Now);
        profile.Approve(Staff, Now);
        return profile;
    }

    public static ProfileFieldOverride Override(string code) => new(code, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
}
