using Matrimony.Payment.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Persistence;

public sealed class PaymentDbContext(DbContextOptions<PaymentDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "payment";

    protected override string Schema => SchemaName;

    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
}
