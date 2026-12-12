using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeActivityVisibilityReader(IReadOnlyDictionary<Guid, ActivityAudience> audiences) : IActivityVisibilityReader
{
    public Task<IReadOnlyDictionary<Guid, ActivityAudience>> ListAudiencesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, ActivityAudience>>(audiences.Where(pair => subjectUserIds.Contains(pair.Key)).ToDictionary());
}
