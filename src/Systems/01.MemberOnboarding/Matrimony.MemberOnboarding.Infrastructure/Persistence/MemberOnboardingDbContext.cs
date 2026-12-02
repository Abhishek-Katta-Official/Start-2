using Matrimony.DataLayer;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence;

public sealed class MemberOnboardingDbContext(DbContextOptions<MemberOnboardingDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "onboarding";

    protected override string Schema => SchemaName;

    public DbSet<OnboardingCase> OnboardingCases => Set<OnboardingCase>();
}
