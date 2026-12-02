using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileRegistrar(IMemberProfileRepository profiles, ProfileCreator creator, ProfileFieldConfigurationResolver configuration, ProfileMetricsRefresher metrics, ProfileChangeCommitter committer, ProfileResponseBuilder responses)
{
    public async Task<MyProfileResponse> RegisterAsync(ProfileCommand command, CreateProfileRequest request, CancellationToken cancellationToken)
    {
        await profiles.EnsureAbsentAsync(command.MemberUserId, cancellationToken);
        var profile = await creator.CreateAsync(command, EnumReader.ReadOptional<ProfileFor>(request.ProfileFor, "Profile for") ?? ProfileFor.Self, EnumReader.ReadOptional<ProfileManagedBy>(request.ManagedBy, "Managed by") ?? ProfileManagedByRule.For(command.Actor), cancellationToken);
        var fields = await configuration.ResolveForMemberAsync(command.MemberUserId, cancellationToken);
        metrics.Refresh(profile, fields);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildMineAsync(profile, fields, cancellationToken);
    }
}
