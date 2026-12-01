using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public static class MatchmakerStaffMappingExtensions
{
    public static void MapMatchmakerStaffColumns(this EntityTypeBuilder<MatchmakerStaff> builder)
    {
        builder.Property(entity => entity.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Languages).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => entity.BranchId);
        builder.HasIndex(entity => entity.UserId);
    }
}
