namespace Matrimony.SharedKernel.History;

public interface IChangeTracked
{
    Guid HistorySubjectUserId { get; }
}
