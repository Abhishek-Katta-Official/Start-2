using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.Tests;

public sealed class JournalingUnitOfWork(List<string> journal, bool fails = false) : IIdentityUnitOfWork
{
    public const string Saved = "saved";

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        if (fails) throw new InvalidOperationException("save failed");
        journal.Add(Saved);
        return Task.CompletedTask;
    }
}
