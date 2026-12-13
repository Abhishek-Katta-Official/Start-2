using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record RegistrationConsents(IReadOnlyList<ConsentDecision> Decisions, string Version, ConsentChannel Channel)
{
    public static readonly RegistrationConsents None = new([], string.Empty, ConsentChannel.Web);
}
