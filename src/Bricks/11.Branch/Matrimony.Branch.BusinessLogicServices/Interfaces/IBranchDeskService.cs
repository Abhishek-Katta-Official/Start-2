using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.BusinessLogicServices.Interfaces;

public interface IBranchDeskService
{
    Task<IReadOnlyList<BranchDeskItemResponse>> ListAsync(Guid staffUserId, CancellationToken cancellationToken);

    Task<BranchDeskDetailResponse> OpenAsync(Guid staffUserId, Guid branchId, CancellationToken cancellationToken);

    Task<BranchDeskDetailResponse> CreateAsync(Guid staffUserId, CreateBranchRequest request, CancellationToken cancellationToken);

    Task<BranchDeskDetailResponse> UpdateAsync(Guid staffUserId, Guid branchId, UpdateBranchRequest request, CancellationToken cancellationToken);

    Task<BranchDeskDetailResponse> SaveHoursAsync(Guid staffUserId, Guid branchId, SaveHoursRequest request, CancellationToken cancellationToken);

    Task<BranchDeskDetailResponse> ChangeStatusAsync(Guid staffUserId, Guid branchId, BranchAction action, ChangeBranchStatusRequest request, CancellationToken cancellationToken);
}
