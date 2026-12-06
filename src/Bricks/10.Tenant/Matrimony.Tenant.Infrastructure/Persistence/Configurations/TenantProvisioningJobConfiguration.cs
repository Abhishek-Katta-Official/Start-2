using Matrimony.DataLayer.Conventions;
using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantProvisioningJobConfiguration : IEntityTypeConfiguration<TenantProvisioningJob>
{
    public void Configure(EntityTypeBuilder<TenantProvisioningJob> builder)
    {
        builder.ToTable("TenantProvisioningJobs");
        builder.Property(job => job.Status).StoreAsRequiredString();
        builder.Property(job => job.CurrentStep).StoreAsRequiredString();
        builder.MapProvisioningJobColumns();
        builder.HasIndex(job => job.IdempotencyKey).IsUnique();
        builder.Ignore(job => job.IsFinished);
    }
}
