namespace Matrimony.SharedKernel.Interests;

public interface IConnectionCapabilityReader
{
    Task<ConnectionCapabilities> ReadAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken);
}
