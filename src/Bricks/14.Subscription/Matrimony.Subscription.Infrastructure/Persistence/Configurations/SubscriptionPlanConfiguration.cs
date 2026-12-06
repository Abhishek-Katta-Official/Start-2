using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("SubscriptionPlans").MapPlanColumns().MapPlanIndexes();
        builder.HasMany(plan => plan.Entitlements).WithOne().HasForeignKey(entitlement => entitlement.SubscriptionPlanId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(plan => plan.Entitlements).UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.HasData(SubscriptionPlanSeed.CreatePlans());
    }
}
