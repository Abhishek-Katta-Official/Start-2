using Matrimony.DataLayer.Conventions;
using Matrimony.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public sealed class PaymentWebhookReceiptConfiguration : IEntityTypeConfiguration<PaymentWebhookReceipt>
{
    public void Configure(EntityTypeBuilder<PaymentWebhookReceipt> builder)
    {
        builder.ToTable("PaymentWebhookReceipts");
        builder.Property(receipt => receipt.Gateway).HasMaxLength(40).IsRequired();
        builder.Property(receipt => receipt.DeduplicationKey).HasMaxLength(250).IsRequired();
        builder.Property(receipt => receipt.ProcessingStatus).StoreAsRequiredString(20);
        builder.Property(receipt => receipt.FailureCode).HasMaxLength(60);
        builder.HasIndex(receipt => new { receipt.DeduplicationKey, receipt.ProcessingStatus });
    }
}
