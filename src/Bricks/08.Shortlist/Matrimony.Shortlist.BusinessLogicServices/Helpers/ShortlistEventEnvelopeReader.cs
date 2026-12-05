using Matrimony.SharedKernel.Shortlists;
using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public static class ShortlistEventEnvelopeReader
{
    public static ShortlistEventEnvelope Read(ShortlistOutboxMessage message) =>
        new(message.Id, message.EventType, message.OwnerUserId, message.ShortlistId, message.ShortlistEntryId, message.CandidateUserId, message.ActorUserId, message.Payload, message.OccurredOn);
}
