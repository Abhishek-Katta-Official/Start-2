using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public static class SubscriptionPlanMappingExtensions
{
    public static EntityTypeBuilder<SubscriptionPlan> MapPlanColumns(this EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.Property(plan => plan.Code).HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.Name).HasMaxLength(64).IsRequired();
        builder.Property(plan => plan.Tagline).HasMaxLength(128).IsRequired();
        builder.Property(plan => plan.PriceLabel).HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.Currency).HasMaxLength(3).IsRequired();
        return builder.MapPlanEnums();
    }

    public static EntityTypeBuilder<SubscriptionPlan> MapPlanIndexes(this EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.HasIndex(plan => new { plan.Code, plan.Version }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(plan => plan.Code).IsUnique().HasFilter("[IsDeleted] = 0 AND [Status] = 'Published'").HasDatabaseName("IX_SubscriptionPlans_Code_Published");
        return builder;
    }

    private static EntityTypeBuilder<SubscriptionPlan> MapPlanEnums(this EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.Property(plan => plan.Kind).StoreAsRequiredString();
        builder.Property(plan => plan.Status).StoreAsRequiredString(20);
        builder.PrimitiveCollection(plan => plan.Features);
        return builder;
    }
}
