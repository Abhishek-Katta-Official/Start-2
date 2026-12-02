using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceTemplateConfiguration : IEntityTypeConfiguration<PreferenceTemplate>
{
    public void Configure(EntityTypeBuilder<PreferenceTemplate> builder)
    {
        builder.ToTable("PreferenceTemplates");
        builder.Property(template => template.Scope).StoreAsRequiredString(20);
        builder.Property(template => template.Name).HasMaxLength(150).IsRequired();
        builder.Property(template => template.Description).HasMaxLength(500);
        builder.Property(template => template.Criteria).StoreAsCriteriaJson();
    }
}
