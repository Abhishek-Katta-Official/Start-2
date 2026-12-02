using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileVersionService(IProfileVersionRepository versions, ProfileLoader loader, ProfileFieldConfigurationResolver configuration, ProfileVersionRestorer restorer, ProfileChangeCommitter committer, ProfileResponseBuilder responses) : IProfileVersionService
{
    public async Task<IReadOnlyList<ProfileVersionResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(memberUserId, cancellationToken);
        return (await versions.ListAsync(profile.Id, cancellationToken)).MapToResponses(profile);
    }

    public async Task<MyProfileResponse> RestoreAsync(ProfileCommand command, int versionNumber, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(command.MemberUserId, cancellationToken);
        var fields = await configuration.ResolveForMemberAsync(command.MemberUserId, cancellationToken);
        await restorer.RestoreAsync(profile, fields, versionNumber, command, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildMineAsync(profile, fields, cancellationToken);
    }
}
