using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class RecoveryDecoy
{
    public static ChallengeResponse For(NormalizedContact? contact) =>
        new(Guid.CreateVersion7(), contact is null ? "your contact" : DestinationMasker.Mask(contact), DateTimeOffset.UtcNow.AddMinutes(15), null);
}
