using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Persistence;

public sealed class PaymentDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<PaymentDbContext>
{
    protected override string Schema => PaymentDbContext.SchemaName;

    protected override PaymentDbContext CreateContext(DbContextOptions<PaymentDbContext> options) =>
        new(options, new PlatformTenantContext());
}
