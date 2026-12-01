using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("SubscriptionPlans");
        builder.HasIndex(plan => plan.Code).IsUnique();
        builder.MapPlanColumns();
        builder.HasData(SubscriptionPlanSeed.Create());
    }
}
