using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class PlanSubscriptionConfiguration : IEntityTypeConfiguration<PlanSubscription>
{
    public void Configure(EntityTypeBuilder<PlanSubscription> builder)
    {
        builder.ToTable("PlanSubscriptions").MapSubscriptionColumns();
        builder.HasIndex(subscription => subscription.SubscriptionNumber).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(subscription => new { subscription.OwnerUserId, subscription.Status });
        builder.HasIndex(subscription => new { subscription.Status, subscription.EndsOn });
    }
}
