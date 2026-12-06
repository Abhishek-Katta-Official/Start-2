using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IPrivacyOversightService
{
    Task<IReadOnlyList<PrivacyAuditEntryResponse>> ListAuditAsync(Guid? subjectUserId, int? take, CancellationToken cancellationToken);

    Task<PrivacySafetyStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);

    Task<PrivacyDecisionResponse> DecideAsync(Guid actorUserId, Guid subjectUserId, string action, CancellationToken cancellationToken);
}
