using Matrimony.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public sealed class PaymentOutboxMessageConfiguration : IEntityTypeConfiguration<PaymentOutboxMessage>
{
    public void Configure(EntityTypeBuilder<PaymentOutboxMessage> builder)
    {
        builder.ToTable("PaymentOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.Purpose).HasMaxLength(40).IsRequired();
        builder.Property(message => message.Currency).HasMaxLength(3).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
