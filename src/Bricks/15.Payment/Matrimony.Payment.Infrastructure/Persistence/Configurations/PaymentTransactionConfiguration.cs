using Matrimony.DataLayer.Conventions;
using Matrimony.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public sealed class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("PaymentTransactions");
        builder.Property(transaction => transaction.TransactionType).StoreAsRequiredString(20);
        builder.Property(transaction => transaction.Status).StoreAsRequiredString(20);
        builder.Property(transaction => transaction.GatewayReference).HasMaxLength(100);
        builder.Property(transaction => transaction.Currency).HasMaxLength(3).IsRequired();
        builder.HasIndex(transaction => new { transaction.PaymentOrderId, transaction.OccurredOn });
    }
}
