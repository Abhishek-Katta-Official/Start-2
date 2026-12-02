using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberMergeHistoryConfiguration : IEntityTypeConfiguration<MemberMergeHistory>
{
    public void Configure(EntityTypeBuilder<MemberMergeHistory> builder)
    {
        builder.ToTable("MemberMergeHistory", table => table.HasCheckConstraint("CK_MemberMergeHistory_Different", "[SourceMemberId] <> [TargetMemberId]"));
        builder.Property(merge => merge.MergeReason).HasMaxLength(300).IsRequired();
        builder.Property(merge => merge.MergeReference).HasMaxLength(100);
        builder.Property(merge => merge.ReversalReference).HasMaxLength(100);
        builder.HasIndex(merge => merge.SourceMemberId);
        builder.HasIndex(merge => merge.TargetMemberId);
    }
}
