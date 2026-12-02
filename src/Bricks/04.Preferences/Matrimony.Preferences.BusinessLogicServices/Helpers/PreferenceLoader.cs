using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceLoader(IPartnerPreferenceRepository repository)
{
    public async Task<PartnerPreference> RequireAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        var preference = await repository.FindByOwnerAsync(command.MemberUserId, cancellationToken) ?? throw PreferenceErrors.NotFound();
        preference.EnsureRevision(command.ExpectedRevision);
        return preference;
    }

    public Task<PartnerPreference?> FindAsync(Guid memberUserId, CancellationToken cancellationToken) => repository.FindByOwnerAsync(memberUserId, cancellationToken);
}
