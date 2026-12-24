using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BranchOpeningPeriodConfiguration : IEntityTypeConfiguration<BranchOpeningPeriod>
{
    public void Configure(EntityTypeBuilder<BranchOpeningPeriod> builder)
    {
        builder.ToTable("BranchOpeningPeriods");
        builder.Property(period => period.Day).StoreAsRequiredString();
        builder.HasIndex(period => period.BranchId);
        builder.HasOne<BureauBranch>().WithMany().HasForeignKey(period => period.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasData(BranchOpeningPeriodSeed.Create());
    }
}
