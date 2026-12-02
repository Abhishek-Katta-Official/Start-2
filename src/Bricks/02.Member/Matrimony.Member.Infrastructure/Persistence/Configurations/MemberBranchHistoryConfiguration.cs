using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberBranchHistoryConfiguration : IEntityTypeConfiguration<MemberBranchHistory>
{
    public void Configure(EntityTypeBuilder<MemberBranchHistory> builder)
    {
        builder.ToTable("MemberBranchHistory");
        builder.Property(assignment => assignment.AssignmentReason).StoreAsRequiredString(30);
        builder.Property(assignment => assignment.Remarks).HasMaxLength(500);
        builder.HasOne<MemberTenant>().WithMany().HasForeignKey(assignment => assignment.MemberTenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(assignment => new { assignment.MemberTenantId, assignment.UnassignedOn });
        builder.HasIndex(assignment => new { assignment.MemberId, assignment.BranchId });
    }
}
