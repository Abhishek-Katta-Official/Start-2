namespace Matrimony.SharedKernel.Authorization;

public interface ISessionValidator
{
    Task<bool> IsActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
}
