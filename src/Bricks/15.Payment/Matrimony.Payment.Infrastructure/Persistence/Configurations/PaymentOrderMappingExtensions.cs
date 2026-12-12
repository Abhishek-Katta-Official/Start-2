using Matrimony.DataLayer.Conventions;
using Matrimony.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Payment.Infrastructure.Persistence.Configurations;

public static class PaymentOrderMappingExtensions
{
    public static EntityTypeBuilder<PaymentOrder> MapOrderColumns(this EntityTypeBuilder<PaymentOrder> builder)
    {
        builder.Property(order => order.OrderNumber).HasMaxLength(30).IsRequired();
        builder.Property(order => order.Purpose).HasMaxLength(40).IsRequired();
        builder.Property(order => order.Currency).HasMaxLength(3).IsRequired();
        builder.Property(order => order.Status).StoreAsRequiredString(20);
        builder.Property(order => order.IdempotencyKey).HasMaxLength(100).IsRequired();
        return builder.MapGatewayColumns();
    }

    public static EntityTypeBuilder<PaymentOrder> MapOrderIndexes(this EntityTypeBuilder<PaymentOrder> builder)
    {
        builder.HasIndex(order => order.OrderNumber).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(order => order.IdempotencyKey).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(order => new { order.Gateway, order.GatewayOrderReference });
        return builder.MapLookupIndexes();
    }

    private static EntityTypeBuilder<PaymentOrder> MapLookupIndexes(this EntityTypeBuilder<PaymentOrder> builder)
    {
        builder.HasIndex(order => new { order.PayerUserId, order.CreatedOn });
        builder.HasIndex(order => new { order.Status, order.ExpiresOn });
        builder.HasIndex(order => new { order.TenantId, order.BranchId, order.CreatedOn });
        return builder;
    }

    private static EntityTypeBuilder<PaymentOrder> MapGatewayColumns(this EntityTypeBuilder<PaymentOrder> builder)
    {
        builder.Property(order => order.Gateway).HasMaxLength(40);
        builder.Property(order => order.GatewayOrderReference).HasMaxLength(100);
        builder.Property(order => order.GatewayPaymentReference).HasMaxLength(100);
        builder.Property(order => order.FailureCode).HasMaxLength(60);
        return builder;
    }
}
