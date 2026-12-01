using Matrimony.Branch.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public static class BureauBranchMappingExtensions
{
    public static void MapBureauBranchColumns(this EntityTypeBuilder<BureauBranch> builder)
    {
        builder.Property(entity => entity.Name).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Address).HasMaxLength(300).IsRequired();
        builder.Property(entity => entity.PhoneNumber).HasMaxLength(20).IsRequired();

    }
}
