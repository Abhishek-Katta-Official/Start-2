using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileNumberSequence(ProfileDbContext context) : IProfileNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        ProfileNumberFormatter.Format((await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{ProfileDbContext.SchemaName}].[{ProfileDbContext.ProfileNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single());
}
