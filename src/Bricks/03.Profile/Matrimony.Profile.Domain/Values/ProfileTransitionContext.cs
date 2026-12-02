namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileTransitionContext(IReadOnlyList<string> MissingFields, DateTimeOffset Now);
