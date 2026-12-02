using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceScopeFilter(PreferenceStaffScope staff)
{
    public async Task<IReadOnlyList<PartnerPreference>> FilterAsync(Guid staffUserId, IReadOnlyList<PartnerPreference> preferences, CancellationToken cancellationToken)
    {
        var scope = await staff.ReadScopeAsync(staffUserId, cancellationToken);
        if (scope.IsPlatformWide) return preferences;
        var visible = new List<PartnerPreference>();
        foreach (var preference in preferences)
        {
            if (await staff.CoversAsync(staffUserId, preference.OwnerUserId, cancellationToken)) visible.Add(preference);
        }
        return visible;
    }
}
