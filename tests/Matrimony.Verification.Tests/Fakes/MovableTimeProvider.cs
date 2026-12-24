namespace Matrimony.Verification.Tests.Fakes;

public sealed class MovableTimeProvider : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Now;
}
