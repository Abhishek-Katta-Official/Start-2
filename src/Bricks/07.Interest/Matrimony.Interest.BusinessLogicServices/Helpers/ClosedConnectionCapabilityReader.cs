using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class ClosedConnectionCapabilityReader : IConnectionCapabilityReader
{
    public Task<ConnectionCapabilities> ReadAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        Task.FromResult(ConnectionCapabilities.None);
}
