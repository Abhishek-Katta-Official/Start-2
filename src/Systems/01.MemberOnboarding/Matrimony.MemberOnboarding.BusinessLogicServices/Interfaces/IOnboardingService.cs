using Matrimony.MemberOnboarding.DTOs.Requests;
using Matrimony.MemberOnboarding.DTOs.Responses;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;

public interface IOnboardingService
{
    Task<OnboardingCaseResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> StartAsync(Guid memberUserId, Guid actorUserId, StartOnboardingRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<OnboardingCaseSummaryResponse>> ListAsync(Guid actorUserId, string? status, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> SubmitAsync(Guid memberUserId, Guid actorUserId, bool isStaff, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> ApproveAsync(Guid memberUserId, Guid reviewerUserId, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> RejectAsync(Guid memberUserId, Guid reviewerUserId, OnboardingReasonRequest request, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> AssignAsync(Guid memberUserId, Guid actorUserId, AssignOnboardingRequest request, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> OverrideStepAsync(Guid memberUserId, Guid actorUserId, OverrideStepRequest request, CancellationToken cancellationToken);

    Task<OnboardingCaseResponse> CancelAsync(Guid memberUserId, Guid actorUserId, OnboardingReasonRequest request, CancellationToken cancellationToken);

    Task RefreshAsync(Guid memberUserId, CancellationToken cancellationToken);
}
