using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class ProfileFieldSettingMappings
{
    public static void MapLimits(this EntityTypeBuilder<ProfileFieldSetting> builder)
    {
        builder.Property(setting => setting.Placeholder).HasMaxLength(150);
        builder.Property(setting => setting.Pattern).HasMaxLength(200);
        builder.Property(setting => setting.MinValue).HasPrecision(14, 2);
        builder.Property(setting => setting.MaxValue).HasPrecision(14, 2);
        builder.HasIndex(setting => new { setting.Scope, setting.ScopeId, setting.FieldCode });
    }
}
