using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Interfaces;

public interface IFieldChangeHistoryService
{
    Task<IReadOnlyList<FieldChangeResponse>> ListAsync(FieldChangeHistoryRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<FieldChangeResponse>> ListForStaffAsync(Guid staffUserId, FieldChangeHistoryRequest request, CancellationToken cancellationToken);

    Task<FieldChangeResponse> RevertAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken);
}
