using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Events;

public sealed record InterestExpired(Guid InterestId, Guid SenderUserId, Guid ReceiverUserId, DateTimeOffset OccurredOn) : IDomainEvent;
