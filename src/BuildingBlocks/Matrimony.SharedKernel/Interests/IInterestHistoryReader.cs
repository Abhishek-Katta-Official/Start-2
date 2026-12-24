namespace Matrimony.SharedKernel.Interests;

public interface IInterestHistoryReader
{
    Task<IReadOnlyList<InterestContact>> ListContactsAsync(Guid memberUserId, CancellationToken cancellationToken);
}
