using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberFieldSettingRepository(MemberDbContext context) : IMemberFieldSettingRepository
{
    public MemberFieldSetting Add(MemberFieldSetting entity) => context.MemberFieldSettings.Add(entity).Entity;

    public void Remove(MemberFieldSetting entity) => context.MemberFieldSettings.Remove(entity);

    public async Task<IReadOnlyList<MemberFieldSetting>> ListAsync(ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.MemberFieldSettings.Where(setting => setting.Scope == scope && setting.ScopeId == scopeId).ToListAsync(cancellationToken);
}
