using Matrimony.DataLayer.Conventions;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public sealed class PaymentRefundConfiguration : IEntityTypeConfiguration<PaymentRefund>
{
    public void Configure(EntityTypeBuilder<PaymentRefund> builder)
    {
        builder.ToTable("PaymentRefunds");
        builder.Property(refund => refund.RefundNumber).HasMaxLength(40).IsRequired();
        builder.Property(refund => refund.Currency).HasMaxLength(3).IsRequired();
        builder.Property(refund => refund.Reason).HasMaxLength(PaymentSettlementRules.MaximumReasonLength).IsRequired();
        builder.Property(refund => refund.Status).StoreAsRequiredString(20);
        MapOutcome(builder);
    }

    private static void MapOutcome(EntityTypeBuilder<PaymentRefund> builder)
    {
        builder.Property(refund => refund.DecisionNote).HasMaxLength(PaymentSettlementRules.MaximumReasonLength);
        builder.Property(refund => refund.GatewayRefundReference).HasMaxLength(100);
        builder.Property(refund => refund.FailureCode).HasMaxLength(60);
        builder.HasIndex(refund => refund.RefundNumber).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(refund => new { refund.PaymentOrderId, refund.RequestedOn });
        builder.HasIndex(refund => new { refund.TenantId, refund.BranchId, refund.Status });
    }
}
