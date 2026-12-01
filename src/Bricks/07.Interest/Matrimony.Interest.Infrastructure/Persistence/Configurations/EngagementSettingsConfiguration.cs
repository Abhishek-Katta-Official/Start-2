using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class EngagementSettingsConfiguration : IEntityTypeConfiguration<EngagementSettings>
{
    public void Configure(EntityTypeBuilder<EngagementSettings> builder) => builder.ToTable("EngagementSettings");
}
