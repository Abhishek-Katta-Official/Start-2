using Matrimony.DataLayer.Conventions;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public sealed class OfflinePaymentConfiguration : IEntityTypeConfiguration<OfflinePayment>
{
    public void Configure(EntityTypeBuilder<OfflinePayment> builder)
    {
        builder.ToTable("OfflinePayments");
        builder.Ignore(payment => payment.PaymentReference);
        builder.Property(payment => payment.Method).StoreAsRequiredString(20);
        builder.Property(payment => payment.Reference).HasMaxLength(100).IsRequired();
        builder.Property(payment => payment.Currency).HasMaxLength(3).IsRequired();
        MapDecision(builder);
    }

    private static void MapDecision(EntityTypeBuilder<OfflinePayment> builder)
    {
        builder.Property(payment => payment.Status).StoreAsRequiredString(20);
        builder.Property(payment => payment.Note).HasMaxLength(PaymentSettlementRules.MaximumReasonLength);
        builder.Property(payment => payment.DecisionNote).HasMaxLength(PaymentSettlementRules.MaximumReasonLength);
        builder.HasIndex(payment => payment.PaymentOrderId).IsUnique().HasFilter("[IsDeleted] = 0 AND [Status] = 'Recorded'");
        builder.HasIndex(payment => new { payment.TenantId, payment.BranchId, payment.Status });
    }
}
