namespace Matrimony.SharedKernel.Interests;

public interface IInterestHistoryReader
{
    Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken);
}
