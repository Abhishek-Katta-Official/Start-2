namespace Matrimony.SharedKernel;

public interface IDomainEvent
{
    DateTimeOffset OccurredOn { get; }
}
