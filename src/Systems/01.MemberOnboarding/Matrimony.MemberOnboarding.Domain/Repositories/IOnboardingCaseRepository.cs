using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;

namespace Matrimony.MemberOnboarding.Domain.Repositories;

public interface IOnboardingCaseRepository
{
    OnboardingCase Add(OnboardingCase onboarding);

    Task<OnboardingCase?> FindByMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OnboardingCase>> ListAsync(OnboardingStatus? status, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    void DiscardChanges();
}
