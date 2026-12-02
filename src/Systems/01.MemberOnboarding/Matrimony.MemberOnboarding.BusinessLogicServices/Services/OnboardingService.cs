using Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;
using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.MemberOnboarding.BusinessLogicServices.Mappers;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Repositories;
using Matrimony.MemberOnboarding.DTOs.Requests;
using Matrimony.MemberOnboarding.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Services;

public sealed class OnboardingService(IOnboardingCaseRepository cases, OnboardingCaseLoader loader, OnboardingRefresher refresher, OnboardingScopeFilter scopeFilter, OnboardingProfileActions profileActions, TimeProvider timeProvider) : IOnboardingService
{
    public async Task<OnboardingCaseResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await cases.FindByMemberAsync(memberUserId, cancellationToken) is null ? null : await loader.RefreshAndMapAsync(memberUserId, cancellationToken);

    public async Task<OnboardingCaseResponse> StartAsync(Guid memberUserId, Guid actorUserId, StartOnboardingRequest request, CancellationToken cancellationToken)
    {
        var channel = EnumReader.ReadOptional<OnboardingChannel>(request.Channel, "Channel") ?? (memberUserId == actorUserId ? OnboardingChannel.Self : OnboardingChannel.Family);
        var onboarding = await cases.FindByMemberAsync(memberUserId, cancellationToken) ?? cases.Add(OnboardingCase.Start(memberUserId, channel, actorUserId, timeProvider.GetUtcNow()));
        await refresher.RefreshAsync(onboarding, cancellationToken);
        await cases.SaveChangesAsync(cancellationToken);
        return onboarding.MapToResponse();
    }

    public async Task<IReadOnlyList<OnboardingCaseSummaryResponse>> ListAsync(Guid actorUserId, string? status, CancellationToken cancellationToken) =>
        (await scopeFilter.FilterAsync(await cases.ListAsync(EnumReader.ReadOptional<OnboardingStatus>(status, "Status"), cancellationToken), actorUserId, cancellationToken)).Select(onboarding => onboarding.MapToSummary()).ToList();

    public async Task<OnboardingCaseResponse> SubmitAsync(Guid memberUserId, Guid actorUserId, bool isStaff, CancellationToken cancellationToken)
    {
        await profileActions.SubmitAsync(memberUserId, actorUserId, isStaff, cancellationToken);
        return await loader.RefreshAndMapAsync(memberUserId, cancellationToken);
    }

    public async Task<OnboardingCaseResponse> ApproveAsync(Guid memberUserId, Guid reviewerUserId, CancellationToken cancellationToken)
    {
        await profileActions.ApproveAsync(memberUserId, reviewerUserId, cancellationToken);
        return await loader.RefreshAndMapAsync(memberUserId, cancellationToken);
    }

    public async Task<OnboardingCaseResponse> RejectAsync(Guid memberUserId, Guid reviewerUserId, OnboardingReasonRequest request, CancellationToken cancellationToken)
    {
        await profileActions.RejectAsync(memberUserId, reviewerUserId, request.Reason, cancellationToken);
        return await loader.RefreshAndMapAsync(memberUserId, cancellationToken);
    }

    public Task<OnboardingCaseResponse> AssignAsync(Guid memberUserId, Guid actorUserId, AssignOnboardingRequest request, CancellationToken cancellationToken) =>
        loader.ChangeAsync(memberUserId, onboarding => onboarding.Assign(request.AssigneeUserId, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<OnboardingCaseResponse> OverrideStepAsync(Guid memberUserId, Guid actorUserId, OverrideStepRequest request, CancellationToken cancellationToken) =>
        loader.ChangeAsync(memberUserId, onboarding => onboarding.OverrideStep(request.StepCode, request.Reason, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<OnboardingCaseResponse> CancelAsync(Guid memberUserId, Guid actorUserId, OnboardingReasonRequest request, CancellationToken cancellationToken) =>
        loader.ChangeAsync(memberUserId, onboarding => onboarding.Cancel(request.Reason, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public async Task RefreshAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        if (await cases.FindByMemberAsync(memberUserId, cancellationToken) is { IsCancelled: false } onboarding) await loader.RefreshQuietlyAsync(onboarding, cancellationToken);
    }
}
