using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberConsentReader(IMemberAccountRepository accounts, IMemberRecordRepository records) : IMemberConsentReader
{
    public async Task<IReadOnlyList<string>> ListActiveConsentsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await accounts.FindByUserAsync(memberUserId, cancellationToken) is { } member
            ? (await records.ListConsentsAsync(member.Id, cancellationToken))
                .GroupBy(consent => consent.ConsentType)
                .Select(group => group.OrderByDescending(consent => consent.CapturedOn).First())
                .Where(consent => consent.IsGranted && consent.WithdrawnOn is null)
                .Select(consent => consent.ConsentType.ToString())
                .ToList()
            : [];
}
