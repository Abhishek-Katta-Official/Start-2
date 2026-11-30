using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel;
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
        builder.Ignore(entity => entity.IsActive);
        builder.Property(entity => entity.Name).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Address).HasMaxLength(300).IsRequired();
        builder.Property(entity => entity.PhoneNumber).HasMaxLength(20).IsRequired();

        builder.HasData(
            new { Id = SeedIdentifiers.HyderabadBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Hyderabad - Banjara Hills", City = "Hyderabad", Address = "Road No. 12, Banjara Hills, Hyderabad 500034", PhoneNumber = "+914012345678", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
            new { Id = SeedIdentifiers.KarimnagarBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Karimnagar - Mukarampura", City = "Karimnagar", Address = "Mukarampura Main Road, Karimnagar 505001", PhoneNumber = "+918782234567", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
            new { Id = SeedIdentifiers.BengaluruBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Bengaluru - Jayanagar", City = "Bengaluru", Address = "11th Main, Jayanagar 4th Block, Bengaluru 560011", PhoneNumber = "+918023456789", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false });
    }
}
