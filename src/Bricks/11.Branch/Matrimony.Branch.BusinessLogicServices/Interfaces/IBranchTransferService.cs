using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;

namespace Matrimony.Branch.BusinessLogicServices.Interfaces;

public interface IBranchTransferService
{
    Task<IReadOnlyList<BranchTransferResponse>> ListAsync(Guid staffUserId, bool isUnfinishedOnly, CancellationToken cancellationToken);

    Task<BranchTransferResponse> RequestAsync(Guid staffUserId, RequestTransferRequest request, CancellationToken cancellationToken);

    Task<BranchTransferResponse> AcceptAsync(Guid staffUserId, Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken);

    Task<BranchTransferResponse> DeclineAsync(Guid staffUserId, Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken);

    Task<BranchTransferResponse> CancelAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken);
}
