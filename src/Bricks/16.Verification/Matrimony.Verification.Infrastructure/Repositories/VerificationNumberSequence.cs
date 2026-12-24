using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationNumberSequence(VerificationDbContext context) : IVerificationNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        $"VER-{(await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{VerificationDbContext.SchemaName}].[{VerificationDbContext.CaseNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single():D6}";
}
