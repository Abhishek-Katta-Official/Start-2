using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.MemberOnboarding.BusinessLogicServices.Mappers;
using Matrimony.MemberOnboarding.Domain.Values;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingFactsReader(IMemberAccountService members, IProfileEditingService profiles, IPartnerPreferenceService preferences, IMemberConsentReader consents, IMembershipTierReader tiers, IMemberPlacementReader placements)
{
    public async Task<OnboardingFacts> ReadAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var member = await members.FindMineAsync(memberUserId, cancellationToken);
        var profile = await profiles.FindAsync(memberUserId, cancellationToken);
        return OnboardingFactsMapper.MapToFacts(member, profile, await ReadRelatedAsync(memberUserId, cancellationToken));
    }

    private async Task<RelatedOnboardingFacts> ReadRelatedAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var hasPreferences = (await preferences.FindMineAsync(memberUserId, cancellationToken))?.Status == "Active";
        var placement = await placements.ReadAsync(memberUserId, cancellationToken);
        return new RelatedOnboardingFacts(hasPreferences, await consents.ListActiveConsentsAsync(memberUserId, cancellationToken), await tiers.HasPaidPlanAsync(memberUserId, cancellationToken), placement.TenantId, placement.BranchId);
    }
}
