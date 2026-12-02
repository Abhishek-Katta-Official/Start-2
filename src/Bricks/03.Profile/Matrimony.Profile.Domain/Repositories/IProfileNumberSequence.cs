namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
