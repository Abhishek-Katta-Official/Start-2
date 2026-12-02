using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class ProfileFieldSettingConfiguration : IEntityTypeConfiguration<ProfileFieldSetting>
{
    public void Configure(EntityTypeBuilder<ProfileFieldSetting> builder)
    {
        builder.ToTable("ProfileFieldSettings");
        builder.Property(setting => setting.Scope).StoreAsRequiredString(20);
        builder.Property(setting => setting.FieldCode).HasMaxLength(60).IsRequired();
        builder.Property(setting => setting.Label).HasMaxLength(150);
        builder.Property(setting => setting.HelpText).HasMaxLength(500);
        builder.MapLimits();
    }
}
