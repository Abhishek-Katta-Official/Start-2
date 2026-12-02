using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberNumberSequenceConfiguration : IEntityTypeConfiguration<MemberNumberSequence>
{
    public void Configure(EntityTypeBuilder<MemberNumberSequence> builder)
    {
        builder.ToTable("MemberNumberSequences");
        builder.Property(sequence => sequence.Prefix).HasMaxLength(20).IsRequired();
        builder.Property(sequence => sequence.ResetPeriod).StoreAsRequiredString(20);
        builder.HasIndex(sequence => new { sequence.TenantId, sequence.BranchId, sequence.IsActive });
        builder.HasData(MemberReferenceSeed.Sequences());
    }
}
