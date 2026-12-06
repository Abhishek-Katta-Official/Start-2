using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface ISafetyReportService
{
    Task<SafetyReportResponse> SubmitAsync(Guid reporterUserId, SubmitSafetyReportRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyReportResponse>> ListMineAsync(Guid reporterUserId, CancellationToken cancellationToken);

    Task<SafetyReportResponse> FindMineAsync(Guid reporterUserId, Guid reportId, CancellationToken cancellationToken);
}
