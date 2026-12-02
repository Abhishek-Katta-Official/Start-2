namespace Matrimony.MemberOnboarding.Domain.Values;

public sealed record OnboardingFacts(
    bool HasMember,
    string? MemberStatus,
    Guid? ProfileId,
    string? ProfileStatus,
    IReadOnlyList<string> ProfileMissingFields,
    bool IsCareerComplete,
    bool HasPreferences,
    int PhotoCount,
    int ApprovedPhotoCount,
    IReadOnlyList<string> ActiveConsents,
    bool HasPaidPlan,
    bool WasPublished,
    string? RejectionReason,
    Guid? TenantId,
    Guid? BranchId)
{
    public bool HasProfile => ProfileId is not null;
}
