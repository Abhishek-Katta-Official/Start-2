using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Events;

public sealed record InterestRejected(Guid InterestId, Guid SenderUserId, Guid ReceiverUserId, DateTimeOffset OccurredOn) : IDomainEvent;
