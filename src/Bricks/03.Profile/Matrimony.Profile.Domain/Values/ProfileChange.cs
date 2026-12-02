using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileChange(ProfileActor Actor, DateTimeOffset Now)
{
    public DateOnly Today => Now.ToDateOnly();
}
