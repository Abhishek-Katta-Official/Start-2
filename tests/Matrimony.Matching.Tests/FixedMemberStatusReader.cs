using Matrimony.SharedKernel.Members;

namespace Matrimony.Matching.Tests;

internal sealed class FixedMemberStatusReader(IReadOnlyDictionary<Guid, string> statuses) : IMemberStatusReader
{
    public Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Task.FromResult(statuses.GetValueOrDefault(memberUserId));

    public Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        Task.FromResult(statuses);
}
