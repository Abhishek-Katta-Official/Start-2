using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Events;

public sealed record InterestAccepted(Guid InterestId, Guid SenderUserId, Guid ReceiverUserId, DateTimeOffset OccurredOn) : IDomainEvent;
