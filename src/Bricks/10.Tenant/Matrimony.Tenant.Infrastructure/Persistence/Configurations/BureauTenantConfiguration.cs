using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class BureauTenantConfiguration : IEntityTypeConfiguration<BureauTenant>
{
    public void Configure(EntityTypeBuilder<BureauTenant> builder)
    {
        builder.ToTable("BureauTenants");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
        builder.Ignore(entity => entity.IsActive);
        builder.Property(entity => entity.Name).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(16).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();

        builder.HasData(
            new { Id = SeedIdentifiers.SriLakshmiTenant, Name = "Sri Lakshmi Marriage Bureau", Code = "SLMB", City = "Hyderabad", Status = BureauTenantStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false });
    }
}
