using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Persistence;

public sealed class MemberDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<MemberDbContext>
{
    protected override string Schema => MemberDbContext.SchemaName;

    protected override MemberDbContext CreateContext(DbContextOptions<MemberDbContext> options) =>
        new(options, new PlatformTenantContext());
}
