using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Tests;

public sealed class FakeProfileUnitOfWork(BusinessRuleException? saveFailure = null) : IProfileUnitOfWork
{
    public int SaveCalls { get; private set; }

    public int DiscardCalls { get; private set; }

    public Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCalls++;
        return saveFailure is null ? Task.FromResult(false) : throw saveFailure;
    }

    public void DiscardChanges() => DiscardCalls++;
}
