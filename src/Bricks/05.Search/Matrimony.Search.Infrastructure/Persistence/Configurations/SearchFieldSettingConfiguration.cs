using Matrimony.DataLayer.Conventions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Configurations;

public sealed class SearchFieldSettingConfiguration : IEntityTypeConfiguration<SearchFieldSetting>
{
    public void Configure(EntityTypeBuilder<SearchFieldSetting> builder)
    {
        builder.ToTable("SearchFieldSettings");
        builder.HasIndex(setting => new { setting.Scope, setting.ScopeId, setting.FieldCode }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.Property(setting => setting.Scope).StoreAsRequiredString(20);
        builder.Property(setting => setting.FieldCode).HasMaxLength(60).IsRequired();
        builder.Property(setting => setting.Label).HasMaxLength(150);
        ConfigureLimits(builder);
    }

    private static void ConfigureLimits(EntityTypeBuilder<SearchFieldSetting> builder)
    {
        builder.Property(setting => setting.HelpText).HasMaxLength(500);
        builder.Property(setting => setting.Operators).StoreAsJsonList();
        builder.Property(setting => setting.MinValue).HasPrecision(18, 2);
        builder.Property(setting => setting.MaxValue).HasPrecision(18, 2);
    }
}
