using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.Domain.Values;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;
using Matrimony.Tenant.Models.ValueObjects;

namespace Matrimony.Tenant.BusinessLogicServices.Mappers;

public static class BureauTenantMapper
{
    public static BureauTenantResponse MapToResponse(this BureauTenant entity) =>
        new(entity.Id, entity.DisplayName, entity.Code, entity.City, entity.TenantType.ToString(), entity.Status.ToString(), entity.CreatedOn);

    public static TenantDetailsResponse MapToDetails(this BureauTenant entity, TenantProvisioningJob? job, IReadOnlyList<string> missingChecks) =>
        new(entity.Id, entity.Code, entity.TenantType.ToString(), entity.Status.ToString(), entity.LegalName, entity.DisplayName, entity.City, entity.CountryCode,
            entity.DefaultCurrency, entity.DefaultTimeZone, entity.DefaultCulture, entity.PrimaryContactName, entity.PrimaryContactEmail, entity.PrimaryContactPhone,
            entity.RegistrationReference, entity.CreatedOn, entity.ActivatedOn, entity.SuspendedOn, entity.ClosureRequestedOn, entity.ClosedOn,
            TenantVersionRules.Describe(entity.RowVersion), TenantLifecycle.AvailableActions(entity.Status).Select(action => action.ToString()).ToList(),
            missingChecks, job?.MapToResponse());

    public static BureauTenantStatistics MapToStatistics(this IReadOnlyList<BureauTenant> entities) =>
        new(entities.Count,
            entities.Count(entity => entity.Status == BureauTenantStatus.Active),
            entities.Count(entity => entity.Status == BureauTenantStatus.Provisioning),
            entities.Count(entity => entity.Status == BureauTenantStatus.Suspended),
            entities.Count(entity => entity.Status is BureauTenantStatus.ClosurePending or BureauTenantStatus.Closed));

    public static BureauTenantStatisticsResponse MapToResponse(this BureauTenantStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ProvisioningCount, statistics.SuspendedCount, statistics.ClosedCount);

    public static TenantDetails MapToDetails(this CreateTenantRequest request) =>
        new(request.LegalName ?? string.Empty, request.DisplayName ?? string.Empty, request.City ?? string.Empty, request.CountryCode ?? string.Empty,
            request.DefaultCurrency ?? string.Empty, request.DefaultTimeZone ?? string.Empty, request.DefaultCulture ?? string.Empty,
            request.PrimaryContactName, request.PrimaryContactEmail, request.PrimaryContactPhone, request.RegistrationReference);

    public static TenantDetails MapToDetails(this UpdateTenantRequest request) =>
        new(request.LegalName ?? string.Empty, request.DisplayName ?? string.Empty, request.City ?? string.Empty, request.CountryCode ?? string.Empty,
            request.DefaultCurrency ?? string.Empty, request.DefaultTimeZone ?? string.Empty, request.DefaultCulture ?? string.Empty,
            request.PrimaryContactName, request.PrimaryContactEmail, request.PrimaryContactPhone, request.RegistrationReference);
}
