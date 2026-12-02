using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileFieldSettingRepository(ProfileDbContext context) : IProfileFieldSettingRepository
{
    public ProfileFieldSetting Add(ProfileFieldSetting setting) => context.ProfileFieldSettings.Add(setting).Entity;

    public void Remove(ProfileFieldSetting setting) => context.ProfileFieldSettings.Remove(setting);

    public async Task<IReadOnlyList<ProfileFieldSetting>> ListAsync(ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.ProfileFieldSettings.Where(setting => setting.Scope == scope && setting.ScopeId == scopeId).ToListAsync(cancellationToken);
}
