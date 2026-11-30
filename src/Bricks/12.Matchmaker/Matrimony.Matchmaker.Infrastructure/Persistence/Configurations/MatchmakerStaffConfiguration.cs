using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerStaffConfiguration : IEntityTypeConfiguration<MatchmakerStaff>
{
    public void Configure(EntityTypeBuilder<MatchmakerStaff> builder)
    {
        builder.ToTable("MatchmakerStaff");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
    }
}
