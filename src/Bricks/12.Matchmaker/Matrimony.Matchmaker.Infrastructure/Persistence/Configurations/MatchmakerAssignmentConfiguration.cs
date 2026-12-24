using Matrimony.DataLayer.Conventions;
using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerAssignmentConfiguration : IEntityTypeConfiguration<MatchmakerAssignment>
{
    private const string ActiveFilter = "[IsDeleted] = 0 AND [Status] = 'Active'";

    public void Configure(EntityTypeBuilder<MatchmakerAssignment> builder)
    {
        builder.ToTable("MatchmakerAssignments");
        ConfigureColumns(builder);
        ConfigureIndexes(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<MatchmakerAssignment> builder)
    {
        builder.Property(assignment => assignment.Status).StoreAsRequiredString();
        builder.Property(assignment => assignment.Reason).HasMaxLength(500).IsRequired();
        builder.Property(assignment => assignment.EndReason).HasMaxLength(500);
        builder.Property(assignment => assignment.ChangeRequestReason).HasMaxLength(500);
        builder.Ignore(assignment => assignment.IsActive);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<MatchmakerAssignment> builder)
    {
        builder.HasIndex(assignment => assignment.MemberUserId).IsUnique().HasFilter(ActiveFilter).HasDatabaseName("IX_MatchmakerAssignments_ActiveMember");
        builder.HasIndex(assignment => new { assignment.MemberUserId, assignment.AssignedOn });
        builder.HasIndex(assignment => new { assignment.MatchmakerId, assignment.Status });
        builder.HasIndex(assignment => new { assignment.MatchmakerUserId, assignment.Status });
        builder.HasIndex(assignment => new { assignment.TenantId, assignment.BranchId, assignment.Status });
    }
}
