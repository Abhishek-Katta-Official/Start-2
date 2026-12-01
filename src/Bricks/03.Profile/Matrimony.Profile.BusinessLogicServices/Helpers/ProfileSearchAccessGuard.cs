using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileSearchAccessGuard(IMemberProfileRepository repository, IFeatureGate featureGate)
{
    public async Task EnsureCanSearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken)
    {
        await EnsurePublishedAsync(userId, cancellationToken);
        await EnsureFiltersAllowedAsync(userId, request, cancellationToken);
    }

    private async Task EnsurePublishedAsync(Guid userId, CancellationToken cancellationToken)
    {
        if ((await repository.FindByOwnerAsync(userId, cancellationToken))?.Status != MemberProfileStatus.Published)
        {
            throw new BusinessRuleException("search.profile_not_published", "Your profile must be verified and published before you can search.");
        }
    }

    private async Task EnsureFiltersAllowedAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken)
    {
        if (request.UsesAdvancedFilters() && !await featureGate.IsEnabledAsync(userId, FeatureCodes.AdvancedSearch, cancellationToken))
        {
            throw new BusinessRuleException("search.upgrade_required", "Height, education and mother tongue filters need the Basic plan or higher.");
        }
    }
}
