using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class PlanEntitlementConfiguration : IEntityTypeConfiguration<PlanEntitlement>
{
    public void Configure(EntityTypeBuilder<PlanEntitlement> builder)
    {
        builder.ToTable("PlanEntitlements");
        builder.Property(entitlement => entitlement.FeatureCode).HasMaxLength(60).IsRequired();
        builder.Property(entitlement => entitlement.ResetPeriod).StoreAsRequiredString(20);
        builder.HasIndex(entitlement => new { entitlement.SubscriptionPlanId, entitlement.FeatureCode }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasData(SubscriptionPlanSeed.CreateEntitlements());
    }
}
