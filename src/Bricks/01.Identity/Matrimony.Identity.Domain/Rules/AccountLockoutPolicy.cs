namespace Matrimony.Identity.Domain.Rules;

public sealed record AccountLockoutPolicy(int MaximumFailedAttempts, TimeSpan LockoutDuration);
