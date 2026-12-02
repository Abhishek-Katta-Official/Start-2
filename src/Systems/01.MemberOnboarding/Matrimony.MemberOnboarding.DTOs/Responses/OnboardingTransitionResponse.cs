namespace Matrimony.MemberOnboarding.DTOs.Responses;

public sealed record OnboardingTransitionResponse(string FromStatus, string ToStatus, string? Reason, Guid? ActorUserId, DateTimeOffset OccurredOn);
