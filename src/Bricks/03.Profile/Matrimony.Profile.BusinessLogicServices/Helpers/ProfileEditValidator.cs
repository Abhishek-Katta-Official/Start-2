using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileEditValidator
{
    public static void Apply(MemberProfile profile, IReadOnlyList<EffectiveProfileField> checkedFields, ProfileCommand command, ProfileChange change, Action<MemberProfile, ProfileChange> apply)
    {
        profile.EnsureVersion(command.ExpectedVersion);
        var before = ProfileFieldValidation.ReadValues(profile, checkedFields);
        apply(profile, change);
        EnsureValid(profile, checkedFields, before, command.Actor.IsStaff);
    }

    private static void EnsureValid(MemberProfile profile, IReadOnlyList<EffectiveProfileField> checkedFields, IReadOnlyDictionary<string, object?> before, bool canEditLockedFields)
    {
        var errors = ProfileFieldValidation.ListErrors(checkedFields, before, ProfileFieldValidation.ReadValues(profile, checkedFields), canEditLockedFields);
        if (errors.Count > 0) throw ProfileErrors.InvalidFields(errors);
    }
}
