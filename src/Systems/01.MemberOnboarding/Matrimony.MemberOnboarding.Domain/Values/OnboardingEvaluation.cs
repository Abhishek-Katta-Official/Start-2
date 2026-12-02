using Matrimony.MemberOnboarding.Domain.Enums;

namespace Matrimony.MemberOnboarding.Domain.Values;

public sealed record OnboardingEvaluation(IReadOnlyList<StepEvaluation> Steps, OnboardingStatus Status, Guid? TenantId, Guid? BranchId);
