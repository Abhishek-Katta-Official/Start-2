using Matrimony.Branch.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public static class BureauBranchMappingExtensions
{
    public static void MapBureauBranchColumns(this EntityTypeBuilder<BureauBranch> builder)
    {
        builder.Property(entity => entity.Code).HasMaxLength(10).IsRequired();
        builder.Property(entity => entity.Name).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Address).HasMaxLength(300).IsRequired();
        builder.MapBureauBranchContact();
    }

    public static void MapBureauBranchIndexes(this EntityTypeBuilder<BureauBranch> builder)
    {
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => new { entity.TenantId, entity.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(entity => entity.TenantId, "IX_BureauBranches_ActiveHeadOffice").IsUnique().HasFilter("[IsDeleted] = 0 AND [Kind] = 'HeadOffice' AND [Status] = 'Active'");
    }

    private static void MapBureauBranchContact(this EntityTypeBuilder<BureauBranch> builder)
    {
        builder.Property(entity => entity.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(entity => entity.Email).HasMaxLength(200);
        builder.Property(entity => entity.TimeZoneId).HasMaxLength(60).IsRequired();
        builder.Property(entity => entity.Kind).StoreAsRequiredString();
        builder.Property(entity => entity.Status).StoreAsRequiredString();
    }
}
