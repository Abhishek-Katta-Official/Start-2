using Matrimony.Notification.BusinessLogicServices.Interfaces;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FixedJitterSource(double fraction) : IJitterSource
{
    public double NextFraction() => fraction;
}
