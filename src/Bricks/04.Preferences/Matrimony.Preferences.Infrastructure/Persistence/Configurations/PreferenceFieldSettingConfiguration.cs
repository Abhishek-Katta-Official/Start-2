using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceFieldSettingConfiguration : IEntityTypeConfiguration<PreferenceFieldSetting>
{
    public void Configure(EntityTypeBuilder<PreferenceFieldSetting> builder)
    {
        builder.ToTable("PreferenceFieldSettings");
        builder.HasIndex(setting => new { setting.Scope, setting.ScopeId, setting.FieldCode }).IsUnique();
        ConfigureText(builder);
        ConfigureRules(builder);
    }

    private static void ConfigureText(EntityTypeBuilder<PreferenceFieldSetting> builder)
    {
        builder.Property(setting => setting.Scope).StoreAsRequiredString(20);
        builder.Property(setting => setting.FieldCode).HasMaxLength(100).IsRequired();
        builder.Property(setting => setting.Label).HasMaxLength(150);
        builder.Property(setting => setting.HelpText).HasMaxLength(500);
        builder.Property(setting => setting.Placeholder).HasMaxLength(150);
    }

    private static void ConfigureRules(EntityTypeBuilder<PreferenceFieldSetting> builder)
    {
        builder.Property(setting => setting.DefaultMode).StoreAsString(20);
        builder.Property(setting => setting.Modes).StoreAsEnumList();
        builder.Property(setting => setting.Operators).StoreAsEnumList();
        builder.Property(setting => setting.MinValue).HasPrecision(18, 2);
        builder.Property(setting => setting.MaxValue).HasPrecision(18, 2);
    }
}
