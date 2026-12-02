using Matrimony.MemberOnboarding.BusinessLogicServices.Mappers;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Repositories;
using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.MemberOnboarding.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingCaseLoader(IOnboardingCaseRepository cases, OnboardingRefresher refresher)
{
    public const string ConflictCode = "onboarding.concurrent_change";

    public const int MaximumAttempts = 4;

    public async Task<OnboardingCase> RequireAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await cases.FindByMemberAsync(memberUserId, cancellationToken) ?? throw OnboardingErrors.NotFound();

    public Task<OnboardingCaseResponse> ChangeAsync(Guid memberUserId, Action<OnboardingCase> change, CancellationToken cancellationToken) =>
        ApplyWithRetryAsync(memberUserId, change, MaximumAttempts, cancellationToken);

    public async Task<OnboardingCaseResponse> RefreshAndMapAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await ChangeAsync(memberUserId, onboarding => onboarding.EnsureOpen(), cancellationToken);

    public async Task RefreshQuietlyAsync(OnboardingCase onboarding, CancellationToken cancellationToken)
    {
        try
        {
            await refresher.RefreshAsync(onboarding, cancellationToken);
            await cases.SaveChangesAsync(cancellationToken);
        }
        catch (BusinessRuleException exception) when (exception.Code == ConflictCode)
        {
            cases.DiscardChanges();
        }
    }

    private async Task<OnboardingCaseResponse> ApplyWithRetryAsync(Guid memberUserId, Action<OnboardingCase> change, int attemptsLeft, CancellationToken cancellationToken)
    {
        try
        {
            return await ApplyAsync(memberUserId, change, cancellationToken);
        }
        catch (BusinessRuleException exception) when (exception.Code == ConflictCode && attemptsLeft > 1)
        {
            cases.DiscardChanges();
            await Task.Delay(TimeSpan.FromMilliseconds(150), cancellationToken);
            return await ApplyWithRetryAsync(memberUserId, change, attemptsLeft - 1, cancellationToken);
        }
    }

    private async Task<OnboardingCaseResponse> ApplyAsync(Guid memberUserId, Action<OnboardingCase> change, CancellationToken cancellationToken)
    {
        var onboarding = await RequireAsync(memberUserId, cancellationToken);
        change(onboarding);
        await refresher.RefreshAsync(onboarding, cancellationToken);
        await cases.SaveChangesAsync(cancellationToken);
        return onboarding.MapToResponse();
    }
}
