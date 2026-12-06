namespace Matrimony.SharedKernel.Safety;

public sealed record PrivacyWithheldSubjects(bool IsActorRestricted, IReadOnlyList<Guid> UserIds)
{
    public IReadOnlyList<Guid> RequireActorAllowed() =>
        IsActorRestricted
            ? throw new BusinessRuleException("privacy_safety.restricted", "This feature is not available for your account right now.")
            : UserIds;
}
