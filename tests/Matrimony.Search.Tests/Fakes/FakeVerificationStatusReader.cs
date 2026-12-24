using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeVerificationStatusReader(params string[] typeCodes) : IVerificationStatusReader
{
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<VerifiedAttribute>>> ListCurrentAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, IReadOnlyList<VerifiedAttribute>>>(memberUserIds.ToDictionary(id => id, _ => (IReadOnlyList<VerifiedAttribute>)typeCodes.Select(Describe).ToList()));

    private static VerifiedAttribute Describe(string typeCode) => new(typeCode, typeCode, string.Empty, string.Empty, SearchTestData.Now, null);
}
