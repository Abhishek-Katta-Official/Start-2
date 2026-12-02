using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence;

public sealed class MemberOnboardingDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<MemberOnboardingDbContext>
{
    protected override string Schema => MemberOnboardingDbContext.SchemaName;

    protected override MemberOnboardingDbContext CreateContext(DbContextOptions<MemberOnboardingDbContext> options) =>
        new(options, new PlatformTenantContext());
}
