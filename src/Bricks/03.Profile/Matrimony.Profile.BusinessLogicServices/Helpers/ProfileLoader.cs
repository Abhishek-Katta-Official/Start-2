using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileLoader(IMemberProfileRepository profiles, ProfileCreator creator)
{
    public async Task<MemberProfile> RequireAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await profiles.FindByOwnerAsync(memberUserId, cancellationToken) ?? throw ProfileErrors.NotFound();

    public async Task<MemberProfile> RequireByIdAsync(Guid profileId, CancellationToken cancellationToken) =>
        await profiles.FindAsync(profileId, cancellationToken) ?? throw ProfileErrors.NotFound();

    public async Task<MemberProfile> FindOrCreateAsync(ProfileCommand command, CancellationToken cancellationToken) =>
        await profiles.FindByOwnerAsync(command.MemberUserId, cancellationToken)
        ?? await creator.CreateAsync(command, ProfileFor.Self, ProfileManagedByRule.For(command.Actor), cancellationToken);
}
