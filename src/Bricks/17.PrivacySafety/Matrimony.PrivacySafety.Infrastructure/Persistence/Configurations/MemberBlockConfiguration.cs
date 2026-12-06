using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class MemberBlockConfiguration : IEntityTypeConfiguration<MemberBlock>
{
    public void Configure(EntityTypeBuilder<MemberBlock> builder)
    {
        builder.ToTable("MemberBlocks");
        builder.Property(block => block.Status).StoreAsRequiredString(20);
        builder.Property(block => block.ReasonCode).StoreAsString(40);
        builder.Property(block => block.Reason).HasMaxLength(MemberBlockRules.MaximumReasonLength);
        builder.HasIndex(block => new { block.BlockerUserId, block.BlockedUserId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(block => new { block.BlockedUserId, block.Status });
    }
}
