namespace Matrimony.SharedKernel.Directory;

public interface IUserDisplayNameReader
{
    Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
