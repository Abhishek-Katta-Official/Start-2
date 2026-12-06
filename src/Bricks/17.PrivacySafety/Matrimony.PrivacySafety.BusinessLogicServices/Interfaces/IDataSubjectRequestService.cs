using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IDataSubjectRequestService
{
    Task<DataSubjectRequestResponse> CreateAsync(Guid userId, CreateDataSubjectRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<DataSubjectRequestResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<DataSubjectRequestResponse> CancelAsync(Guid userId, Guid requestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DataSubjectRequestResponse>> ListOpenAsync(CancellationToken cancellationToken);

    Task<DataSubjectRequestResponse> MoveAsync(Guid actorUserId, Guid requestId, MoveDataSubjectRequest request, CancellationToken cancellationToken);
}
