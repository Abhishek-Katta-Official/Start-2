using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Rules;

public static class PhotoAccessRequestPolicy
{
    public const int DailyLimit = 10;

    public const int CooldownDays = 30;

    public static DateTimeOffset StartOfDay(DateTimeOffset now) => new(now.UtcDateTime.Date, TimeSpan.Zero);

    public static DateTimeOffset NextAllowedOn(DateTimeOffset closedOn) => closedOn.AddDays(CooldownDays);

    public static bool IsCoolingDown(PhotoAccessRequestStatus status, DateTimeOffset? closedOn, DateTimeOffset now) =>
        PhotoAccessRequestLifecycle.StartsCooldown(status) && closedOn is { } closed && now < NextAllowedOn(closed);

    public static void EnsureCooledDown(PhotoAccessRequestStatus status, DateTimeOffset? closedOn, DateTimeOffset now)
    {
        if (IsCoolingDown(status, closedOn, now)) throw ProfileErrors.PhotoRequestCooldown(NextAllowedOn(closedOn!.Value));
    }

    public static void EnsureWithinDailyLimit(int requestsToday)
    {
        if (requestsToday >= DailyLimit) throw ProfileErrors.PhotoRequestLimit();
    }

    public static PhotoRequestStanding ReadStanding(PhotoAccessRequestStatus? status, DateTimeOffset? closedOn, DateTimeOffset now) => status switch
    {
        PhotoAccessRequestStatus.Pending => PhotoRequestStanding.Pending,
        PhotoAccessRequestStatus.Approved => PhotoRequestStanding.Approved,
        { } closed when IsCoolingDown(closed, closedOn, now) => PhotoRequestStanding.CoolingDown,
        _ => PhotoRequestStanding.None,
    };
}
