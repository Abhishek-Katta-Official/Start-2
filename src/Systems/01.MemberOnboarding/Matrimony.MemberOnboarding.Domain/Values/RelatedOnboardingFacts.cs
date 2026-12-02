namespace Matrimony.MemberOnboarding.Domain.Values;

public sealed record RelatedOnboardingFacts(bool HasPreferences, IReadOnlyList<string> ActiveConsents, bool HasPaidPlan, Guid? TenantId, Guid? BranchId);
