using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public static class TenantProvisioningJobMappingExtensions
{
    public static void MapProvisioningJobColumns(this EntityTypeBuilder<TenantProvisioningJob> builder)
    {
        builder.Property(job => job.JobType).HasMaxLength(32).IsRequired();
        builder.Property(job => job.LastErrorCode).HasMaxLength(100);
        builder.Property(job => job.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.Property(job => job.OwnerEmail).HasMaxLength(254).IsRequired();
        builder.Property(job => job.DefaultBranchName).HasMaxLength(150).IsRequired();
    }
}
