using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Repositories;
using Matrimony.MemberOnboarding.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.MemberOnboarding.Infrastructure.Repositories;

public sealed class OnboardingCaseRepository(MemberOnboardingDbContext context) : IOnboardingCaseRepository
{
    public OnboardingCase Add(OnboardingCase onboarding) => context.OnboardingCases.Add(onboarding).Entity;

    public Task<OnboardingCase?> FindByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        context.OnboardingCases.Include(onboarding => onboarding.Steps).Include(onboarding => onboarding.Issues).Include(onboarding => onboarding.Transitions)
            .AsSplitQuery().FirstOrDefaultAsync(onboarding => onboarding.MemberUserId == memberUserId, cancellationToken);

    public async Task<IReadOnlyList<OnboardingCase>> ListAsync(OnboardingStatus? status, CancellationToken cancellationToken) =>
        await context.OnboardingCases.AsNoTracking().Include(onboarding => onboarding.Steps)
            .Where(onboarding => status == null || onboarding.Status == status)
            .OrderByDescending(onboarding => onboarding.LastEvaluatedOn ?? onboarding.StartedOn).Take(500).ToListAsync(cancellationToken);

    public void DiscardChanges() => context.ChangeTracker.Clear();

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new SharedKernel.BusinessRuleException("onboarding.concurrent_change", "The onboarding case changed at the same time. Reload and try again.");
        }
    }
}
