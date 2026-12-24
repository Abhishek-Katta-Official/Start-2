using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public static class MatchmakerStaffMappingExtensions
{
    public static void MapMatchmakerStaffColumns(this EntityTypeBuilder<MatchmakerStaff> builder)
    {
        builder.Property(entity => entity.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Languages).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.CapacityLimit).HasDefaultValue(CapacityRules.Default);
        builder.HasIndex(entity => entity.BranchId);
        builder.HasIndex(entity => entity.UserId).IsUnique().HasFilter("[Status] <> N'Archived' AND [IsDeleted] = 0");
    }
}
