using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BureauBranchConfiguration : IEntityTypeConfiguration<BureauBranch>
{
    public void Configure(EntityTypeBuilder<BureauBranch> builder)
    {
        builder.ToTable("BureauBranches");
        builder.Property(entity => entity.Status).StoreAsRequiredString();
        builder.HasIndex(entity => entity.Status);
        builder.Ignore(entity => entity.IsActive);
        builder.MapBureauBranchColumns();
        builder.HasData(BureauBranchSeed.Create());
    }
}
