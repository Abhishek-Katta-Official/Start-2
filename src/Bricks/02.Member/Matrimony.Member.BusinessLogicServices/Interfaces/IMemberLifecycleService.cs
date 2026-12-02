using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberLifecycleService
{
    Task<MemberDetailsResponse> ApplyAsync(Guid actorUserId, Guid memberId, string action, LifecycleRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberStatusHistoryResponse>> ListStatusHistoryAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);
}
