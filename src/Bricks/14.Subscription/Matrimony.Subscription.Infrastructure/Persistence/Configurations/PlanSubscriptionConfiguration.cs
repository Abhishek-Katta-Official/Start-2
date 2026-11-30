using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class PlanSubscriptionConfiguration : IEntityTypeConfiguration<PlanSubscription>
{
    public void Configure(EntityTypeBuilder<PlanSubscription> builder)
    {
        builder.ToTable("PlanSubscriptions");

        builder.Property(subscription => subscription.PlanCode).HasMaxLength(32).IsRequired();
        builder.Property(subscription => subscription.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(subscription => subscription.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(subscription => new { subscription.OwnerUserId, subscription.Status });
    }
}
