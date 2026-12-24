using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerPeople(IProfileClaimReader profiles, IUserDisplayNameReader accounts)
{
    public async Task<IReadOnlyDictionary<Guid, string>> ListNamesAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken)
    {
        var fromProfiles = (await profiles.ListAsync(userIds, cancellationToken)).ToDictionary(profile => profile.OwnerUserId, profile => profile.DisplayName);
        var fromAccounts = await accounts.ListDisplayNamesAsync(userIds, cancellationToken);
        return userIds.Distinct()
            .Select(userId => (userId, Name: fromProfiles.GetValueOrDefault(userId) ?? fromAccounts.GetValueOrDefault(userId)))
            .Where(person => person.Name is not null)
            .ToDictionary(person => person.userId, person => person.Name!);
    }
}
