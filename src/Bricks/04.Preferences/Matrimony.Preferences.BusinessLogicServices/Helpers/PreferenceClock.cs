namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceClock(TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();
}
