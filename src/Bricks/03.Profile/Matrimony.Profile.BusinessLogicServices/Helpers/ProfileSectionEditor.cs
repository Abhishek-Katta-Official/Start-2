using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileSectionEditor(ProfileLoader loader, ProfileFieldConfigurationResolver configuration, ProfileEditRecorder recorder, ProfileChangeCommitter committer, ProfileResponseBuilder responses, ProfileClock clock)
{
    public async Task<MyProfileResponse> EditAsync(ProfileCommand command, ProfileSection section, Action<MemberProfile, ProfileChange> apply, CancellationToken cancellationToken)
    {
        var profile = await loader.FindOrCreateAsync(command, cancellationToken);
        var fields = await configuration.ResolveForMemberAsync(command.MemberUserId, cancellationToken);
        ProfileEditValidator.Apply(profile, fields.Where(field => field.Section == section).ToList(), command, clock.Change(command.Actor), apply);
        recorder.RecordSection(profile, fields, section, command.Actor);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildMineAsync(profile, fields, cancellationToken);
    }
}
