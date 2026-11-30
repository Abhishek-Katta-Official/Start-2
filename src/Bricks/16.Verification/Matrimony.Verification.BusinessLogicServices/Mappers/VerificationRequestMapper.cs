using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.DTOs.Responses;
using Matrimony.Verification.Models.ValueObjects;

namespace Matrimony.Verification.BusinessLogicServices.Mappers;

public static class VerificationRequestMapper
{
    public static VerificationRequestResponse MapToResponse(this VerificationRequest entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static VerificationRequestStatisticsResponse MapToResponse(this VerificationRequestStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
