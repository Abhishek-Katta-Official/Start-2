using Matrimony.Subscription.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public static class SubscriptionPlanMappingExtensions
{
    public static void MapPlanColumns(this EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.Property(plan => plan.Code).HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.Name).HasMaxLength(64).IsRequired();
        builder.Property(plan => plan.Tagline).HasMaxLength(128).IsRequired();
        builder.Property(plan => plan.PriceLabel).HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.Kind).StoreAsRequiredString();
        builder.MapPlanCollections();
    }

    private static void MapPlanCollections(this EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.PrimitiveCollection(plan => plan.Features);
        builder.PrimitiveCollection(plan => plan.FeatureCodes);
    }
}
