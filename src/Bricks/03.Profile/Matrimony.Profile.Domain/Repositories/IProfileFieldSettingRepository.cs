using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileFieldSettingRepository
{
    ProfileFieldSetting Add(ProfileFieldSetting setting);

    void Remove(ProfileFieldSetting setting);

    Task<IReadOnlyList<ProfileFieldSetting>> ListAsync(ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);
}
