using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public static class PlanSubscriptionMappingExtensions
{
    public static EntityTypeBuilder<PlanSubscription> MapSubscriptionColumns(this EntityTypeBuilder<PlanSubscription> builder)
    {
        builder.Property(subscription => subscription.SubscriptionNumber).HasMaxLength(30).IsRequired();
        builder.Property(subscription => subscription.PlanCode).HasMaxLength(32).IsRequired();
        builder.Property(subscription => subscription.Currency).HasMaxLength(3).IsRequired();
        builder.Property(subscription => subscription.CancellationReason).HasMaxLength(200);
        return builder.MapSubscriptionEnums();
    }

    private static EntityTypeBuilder<PlanSubscription> MapSubscriptionEnums(this EntityTypeBuilder<PlanSubscription> builder)
    {
        builder.Property(subscription => subscription.Kind).StoreAsRequiredString();
        builder.Property(subscription => subscription.Status).StoreAsRequiredString();
        builder.Property(subscription => subscription.SubscriberType).StoreAsRequiredString(20);
        return builder;
    }
}
