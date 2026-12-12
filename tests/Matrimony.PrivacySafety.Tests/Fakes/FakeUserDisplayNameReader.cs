using Matrimony.SharedKernel.Directory;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakeUserDisplayNameReader(IReadOnlyDictionary<Guid, string> names) : IUserDisplayNameReader
{
    public int CallCount { get; private set; }

    public Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        CallCount += 1;
        return Task.FromResult<IReadOnlyDictionary<Guid, string>>(names.Where(pair => userIds.Contains(pair.Key)).ToDictionary());
    }
}
