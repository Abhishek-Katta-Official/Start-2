using System.Diagnostics;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestClock(TimeProvider timeProvider)
{
    private readonly string _correlationId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");

    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public InterestChange Change(InterestActor? actor, string? reason = null) => new(actor, Now, reason, _correlationId);

    public static DateTimeOffset StartOfDay(DateTimeOffset now) => new(now.UtcDateTime.Date, TimeSpan.Zero);
}
