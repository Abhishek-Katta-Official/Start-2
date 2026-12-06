using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IRestrictionService
{
    Task<IReadOnlyList<SafetyRestrictionResponse>> ListForSubjectAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyRestrictionResponse>> ListPendingApprovalAsync(CancellationToken cancellationToken);

    Task<SafetyRestrictionResponse> ReviewAsync(Guid actorUserId, Guid restrictionId, ReviewRestrictionRequest request, CancellationToken cancellationToken);

    Task<SafetyRestrictionResponse> LiftAsync(Guid actorUserId, Guid restrictionId, CancellationToken cancellationToken);

    Task<SafetyRestrictionResponse> DecideAppealAsync(Guid actorUserId, Guid restrictionId, DecideAppealRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MyRestrictionResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<MyRestrictionResponse> AppealAsync(Guid userId, Guid restrictionId, SubmitAppealRequest request, CancellationToken cancellationToken);
}
