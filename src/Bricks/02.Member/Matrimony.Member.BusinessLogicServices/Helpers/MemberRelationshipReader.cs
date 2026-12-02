using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberRelationshipReader(IMemberRecordRepository records, IMemberAccountRepository accounts)
{
    public async Task<IReadOnlyList<MemberRelationshipResponse>> ListAsync(Guid memberId, CancellationToken cancellationToken)
    {
        var relationships = await records.ListRelationshipsAsync(memberId, cancellationToken);
        var others = await accounts.ListByIdsAsync(relationships.Select(relationship => relationship.OtherMemberId(memberId)).Distinct().ToList(), cancellationToken);
        var numbers = others.ToDictionary(member => member.Id, member => member.MemberNumber);
        return relationships.Select(relationship => relationship.MapToResponse(memberId, numbers.GetValueOrDefault(relationship.OtherMemberId(memberId)))).ToList();
    }
}
