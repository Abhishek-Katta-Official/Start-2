using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.DTOs.Responses;
using Matrimony.Shortlist.Models.ValueObjects;

namespace Matrimony.Shortlist.BusinessLogicServices.Mappers;

public static class ShortlistEntryMapper
{
    public static ShortlistEntryResponse MapToResponse(this ShortlistEntry entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static ShortlistEntryStatisticsResponse MapToResponse(this ShortlistEntryStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
