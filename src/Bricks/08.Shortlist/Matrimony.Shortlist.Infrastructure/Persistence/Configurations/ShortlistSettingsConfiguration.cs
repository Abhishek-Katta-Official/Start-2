using Matrimony.Shortlist.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistSettingsConfiguration : IEntityTypeConfiguration<ShortlistSettings>
{
    public void Configure(EntityTypeBuilder<ShortlistSettings> builder) => builder.ToTable("ShortlistSettings");
}
