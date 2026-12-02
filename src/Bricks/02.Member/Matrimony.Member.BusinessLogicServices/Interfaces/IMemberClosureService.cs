using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberClosureService
{
    Task<MemberDeletionRequestResponse> RequestAsync(Guid actorUserId, Guid memberId, CreateDeletionRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberDeletionRequestResponse>> ListAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<MemberDeletionRequestResponse> ReviewAsync(Guid actorUserId, Guid memberId, Guid requestId, ReviewDeletionRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberDeletionRequestResponse>> ListOpenAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<MemberDetailsResponse> CloseAsync(Guid actorUserId, Guid memberId, LifecycleRequest request, CancellationToken cancellationToken);
}
