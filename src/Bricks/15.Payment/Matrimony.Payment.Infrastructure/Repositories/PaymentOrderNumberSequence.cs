using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentOrderNumberSequence(PaymentDbContext context) : IPaymentOrderNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        $"PAY-{(await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{PaymentDbContext.SchemaName}].[{PaymentDbContext.OrderNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single():D6}";
}
