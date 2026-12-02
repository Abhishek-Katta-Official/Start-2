using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberFieldSettingRepository
{
    MemberFieldSetting Add(MemberFieldSetting entity);

    void Remove(MemberFieldSetting entity);

    Task<IReadOnlyList<MemberFieldSetting>> ListAsync(ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);
}
