using Matrimony.Branch.DTOs.Responses;

namespace Matrimony.Branch.BusinessLogicServices.Interfaces;

public interface IMemberTransferService
{
    Task<IReadOnlyList<MemberTransferResponse>> ListAsync(Guid actorUserId, Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTransferResponse>> RefuseAsync(Guid actorUserId, Guid memberUserId, Guid transferId, CancellationToken cancellationToken);
}
