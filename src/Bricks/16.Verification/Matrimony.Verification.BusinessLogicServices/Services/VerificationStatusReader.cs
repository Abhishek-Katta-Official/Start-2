using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Mappers;
using Matrimony.Verification.Domain.Repositories;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationStatusReader(IVerificationCaseRepository cases, TimeProvider timeProvider) : IVerificationStatusReader
{
    public async Task<IReadOnlyDictionary<Guid, IReadOnlyList<VerifiedAttribute>>> ListCurrentAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        (memberUserIds.Count == 0 ? [] : await cases.ListVerifiedAsync(memberUserIds, timeProvider.GetUtcNow(), cancellationToken))
            .GroupBy(item => item.MemberUserId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<VerifiedAttribute>)group.OrderBy(item => item.TypeCode).Select(item => item.MapToVerifiedAttribute()).ToList());
}
