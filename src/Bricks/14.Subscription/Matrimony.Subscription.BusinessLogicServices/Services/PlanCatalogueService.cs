using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class PlanCatalogueService(ISubscriptionPlanRepository plans, ISubscriptionUnitOfWork unitOfWork, TimeProvider timeProvider) : IPlanCatalogueService
{
    public async Task<IReadOnlyList<SubscriptionPlanResponse>> ListPublishedAsync(CancellationToken cancellationToken) =>
        (await plans.ListPublishedAsync(cancellationToken)).Select(plan => plan.MapToResponse()).ToList();

    public async Task<IReadOnlyList<SubscriptionPlanResponse>> ListVersionsAsync(string code, CancellationToken cancellationToken) =>
        (await plans.ListVersionsAsync(code.Trim().ToUpperInvariant(), cancellationToken)).Select(plan => plan.MapToResponse()).ToList();

    public async Task<SubscriptionPlanResponse> CreateDraftAsync(PlanDraftRequest request, CancellationToken cancellationToken)
    {
        var draft = request.MapToDraft();
        var versions = await plans.ListVersionsAsync(draft.Code.Trim().ToUpperInvariant(), cancellationToken);
        if (versions.Any(version => version.Status == PlanVersionStatus.Draft)) throw SubscriptionErrors.Conflict("This plan already has a draft version. Change or publish it first.");
        var plan = SubscriptionPlan.Draft(draft, (versions.FirstOrDefault()?.Version ?? 0) + 1);
        return await SaveAsync(plan, true, cancellationToken);
    }

    public async Task<SubscriptionPlanResponse> ReviseDraftAsync(Guid planVersionId, PlanDraftRequest request, CancellationToken cancellationToken)
    {
        var plan = await plans.RequireAsync(planVersionId, cancellationToken);
        plan.Revise(request.MapToDraft());
        return await SaveAsync(plan, false, cancellationToken);
    }

    public async Task<SubscriptionPlanResponse> PublishAsync(Guid planVersionId, CancellationToken cancellationToken)
    {
        var plan = await plans.RequireAsync(planVersionId, cancellationToken);
        var current = (await plans.ListVersionsAsync(plan.Code, cancellationToken)).FirstOrDefault(version => version.Status == PlanVersionStatus.Published);
        current?.Retire(timeProvider.GetUtcNow());
        plan.Publish(timeProvider.GetUtcNow());
        return await SaveAsync(plan, false, cancellationToken);
    }

    private async Task<SubscriptionPlanResponse> SaveAsync(SubscriptionPlan plan, bool isNew, CancellationToken cancellationToken)
    {
        if (isNew) plans.Add(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return plan.MapToResponse();
    }
}
