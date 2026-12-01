using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Events;

public sealed record ShortlistCreated(Guid ShortlistEntryId, Guid OwnerUserId, Guid CandidateUserId, DateTimeOffset OccurredOn) : IDomainEvent;
