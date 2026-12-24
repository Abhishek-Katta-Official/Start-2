using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BureauBranchConfiguration : IEntityTypeConfiguration<BureauBranch>
{
    public void Configure(EntityTypeBuilder<BureauBranch> builder)
    {
        builder.ToTable("BureauBranches");
        builder.Ignore(entity => entity.IsActive);
        builder.MapBureauBranchColumns();
        builder.MapBureauBranchIndexes();
        builder.HasData(BureauBranchSeed.Create());
    }
}
