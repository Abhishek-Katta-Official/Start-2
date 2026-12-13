using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Profile.Tests;

public sealed class FakeStaffScopeReader(StaffScope scope) : IStaffScopeReader
{
    public int Calls { get; private set; }

    public Task<StaffScope> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(scope);
    }
}
