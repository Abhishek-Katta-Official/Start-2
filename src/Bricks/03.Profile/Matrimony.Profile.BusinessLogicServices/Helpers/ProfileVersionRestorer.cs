using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileVersionRestorer(IProfileVersionRepository versions, ProfileEditRecorder recorder, ProfileClock clock)
{
    public async Task RestoreAsync(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, int versionNumber, ProfileCommand command, CancellationToken cancellationToken)
    {
        var version = await versions.FindAsync(profile.Id, versionNumber, cancellationToken) ?? throw ProfileErrors.InvalidField("version", $"Version {versionNumber} does not exist.");
        var snapshot = ProfileSnapshotSerializer.Deserialize(version.Snapshot);
        ProfileEditValidator.Apply(profile, fields, command, clock.Change(command.Actor), (target, change) => target.RestoreFrom(snapshot, change));
        recorder.RecordRestore(profile, fields, versionNumber, command.Actor);
    }
}
