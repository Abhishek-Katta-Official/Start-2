using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Subscription.Infrastructure.Persistence.Configurations;

public sealed class SubscriptionOutboxMessageConfiguration : IEntityTypeConfiguration<SubscriptionOutboxMessage>
{
    public void Configure(EntityTypeBuilder<SubscriptionOutboxMessage> builder)
    {
        builder.ToTable("SubscriptionOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.PlanCode).HasMaxLength(32).IsRequired();
        builder.Property(message => message.Status).HasMaxLength(32).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
