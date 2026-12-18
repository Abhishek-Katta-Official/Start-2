using Matrimony.Notification.BusinessLogicServices.Interfaces;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class SharedRandomJitterSource : IJitterSource
{
    public double NextFraction() => Random.Shared.NextDouble();
}
