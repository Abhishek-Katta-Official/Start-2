using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileClock(TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public DateOnly Today => Now.ToDateOnly();

    public ProfileChange Change(ProfileActor actor) => new(actor, Now);
}
