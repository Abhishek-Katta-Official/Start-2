using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberFieldSettingIndexExtensions
{
    public static void MapIndexes(this EntityTypeBuilder<MemberFieldSetting> builder)
    {
        builder.Property(setting => setting.Placeholder).HasMaxLength(100);
        builder.HasIndex(setting => new { setting.Scope, setting.ScopeId, setting.PropertyName }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
