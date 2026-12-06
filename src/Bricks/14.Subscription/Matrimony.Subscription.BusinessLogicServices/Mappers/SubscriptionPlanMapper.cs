using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class SubscriptionPlanMapper
{
    public static SubscriptionPlanResponse MapToResponse(this SubscriptionPlan plan) =>
        new(
            plan.Id, plan.Code, plan.Version, plan.Status.ToString(), plan.Name, plan.Tagline, plan.PriceLabel, plan.PriceMinorUnits,
            plan.PriceMinorUnits is { } price ? (int)(price / 100) : null, plan.Currency, plan.TaxInclusive, plan.IsSelfService, plan.Kind.ToString(), plan.DurationDays,
            plan.Features, plan.Entitlements.Select(entitlement => entitlement.FeatureCode).ToList(),
            plan.Entitlements.Select(entitlement => new PlanEntitlementResponse(entitlement.FeatureCode, entitlement.Limit, entitlement.ResetPeriod.ToString())).ToList(),
            plan.PublishedOn);

    public static PlanDraft MapToDraft(this PlanDraftRequest request) =>
        new(
            request.Code ?? string.Empty, request.Name ?? string.Empty, request.Tagline ?? string.Empty, request.PriceMinorUnits, request.Currency ?? "INR", request.TaxInclusive,
            EnumReader.Read<PlanKind>(request.Kind, "Kind"), request.DurationDays, request.SortOrder, request.Features ?? [],
            (request.Entitlements ?? []).Select(entitlement => new PlanEntitlementDraft(entitlement.FeatureCode ?? string.Empty, entitlement.Limit, EnumReader.ReadOptional<EntitlementResetPeriod>(entitlement.ResetPeriod, "ResetPeriod") ?? EntitlementResetPeriod.None)).ToList());
}
