using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class MemberBlockConfiguration : IEntityTypeConfiguration<MemberBlock>
{
    public void Configure(EntityTypeBuilder<MemberBlock> builder)
    {
        builder.ToTable("MemberBlocks");
        builder.Property(block => block.Reason).HasMaxLength(500);
        builder.HasIndex(block => new { block.BlockerUserId, block.BlockedUserId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(block => block.BlockedUserId);
    }
}
