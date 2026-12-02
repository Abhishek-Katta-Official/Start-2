using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberTagAssignmentConfiguration : IEntityTypeConfiguration<MemberTagAssignment>
{
    public void Configure(EntityTypeBuilder<MemberTagAssignment> builder)
    {
        builder.ToTable("MemberTagAssignments");
        builder.HasOne<MemberTag>().WithMany().HasForeignKey(assignment => assignment.MemberTagId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(assignment => new { assignment.MemberId, assignment.MemberTagId }).IsUnique().HasFilter("[RemovedOn] IS NULL AND [IsDeleted] = 0");
    }
}
