using Matrimony.SharedKernel.Members;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeMemberDirectory : IMemberStatusReader, IMemberPlacementReader
{
    public Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult<string?>("Active");

    public Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, string>>(memberUserIds.ToDictionary(id => id, _ => "Active"));

    public Task<MemberPlacement> ReadAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(MemberPlacement.None);
}
