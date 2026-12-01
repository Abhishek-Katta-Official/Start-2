using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Interfaces;

public interface IBackOfficeService
{
    Task<IReadOnlyList<BackOfficeCaseResponse>> ListAsync(CancellationToken cancellationToken);

    Task<BackOfficeCaseResponse> OpenAsync(OpenBackOfficeCaseRequest request, Guid actorUserId, CancellationToken cancellationToken);

    Task<BackOfficeCaseResponse> DecideAsync(Guid id, string decision, DecideBackOfficeCaseRequest request, Guid actorUserId, CancellationToken cancellationToken);
}
