using Matrimony.Branch.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BranchClosedDateConfiguration : IEntityTypeConfiguration<BranchClosedDate>
{
    public void Configure(EntityTypeBuilder<BranchClosedDate> builder)
    {
        builder.ToTable("BranchClosedDates");
        builder.Property(closed => closed.Reason).HasMaxLength(100).IsRequired();
        builder.HasIndex(closed => new { closed.BranchId, closed.Date });
        builder.HasOne<BureauBranch>().WithMany().HasForeignKey(closed => closed.BranchId).OnDelete(DeleteBehavior.Restrict);
    }
}
