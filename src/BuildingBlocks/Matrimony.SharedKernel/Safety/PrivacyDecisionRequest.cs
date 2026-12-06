namespace Matrimony.SharedKernel.Safety;

public sealed record PrivacyDecisionRequest(Guid ActorUserId, Guid SubjectUserId, string Action);
