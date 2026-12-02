using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberFieldSettingConfiguration : IEntityTypeConfiguration<MemberFieldSetting>
{
    public void Configure(EntityTypeBuilder<MemberFieldSetting> builder)
    {
        builder.ToTable("MemberFieldSettings");
        builder.Property(setting => setting.Scope).StoreAsRequiredString(20);
        builder.Property(setting => setting.PropertyName).HasMaxLength(60).IsRequired();
        builder.Property(setting => setting.Label).HasMaxLength(100);
        builder.Property(setting => setting.HelpText).HasMaxLength(300);
        builder.MapIndexes();
    }
}
