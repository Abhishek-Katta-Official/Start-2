using Matrimony.DataLayer.Conventions;
using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class SubscriptionStatusHistoryConfiguration : IEntityTypeConfiguration<SubscriptionStatusHistory>
{
    public void Configure(EntityTypeBuilder<SubscriptionStatusHistory> builder)
    {
        builder.ToTable("SubscriptionStatusHistory");
        builder.Property(history => history.FromStatus).StoreAsString();
        builder.Property(history => history.ToStatus).StoreAsRequiredString();
        builder.Property(history => history.Reason).HasMaxLength(200).IsRequired();
        builder.HasIndex(history => new { history.SubscriptionId, history.ChangedOn });
    }
}
