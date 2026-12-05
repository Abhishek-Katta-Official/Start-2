using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Values;

public sealed record ShortlistActivityRecord(Guid ShortlistId, Guid? ShortlistEntryId, Guid OwnerUserId, Guid ActorUserId, ShortlistActivityAction Action, string? Detail = null);
