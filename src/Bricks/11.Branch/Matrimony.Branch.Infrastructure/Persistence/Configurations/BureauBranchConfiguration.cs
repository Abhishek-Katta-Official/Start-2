using Matrimony.Branch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BureauBranchConfiguration : IEntityTypeConfiguration<BureauBranch>
{
    public void Configure(EntityTypeBuilder<BureauBranch> builder)
    {
        builder.ToTable("BureauBranches");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
    }
}
