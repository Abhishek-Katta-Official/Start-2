using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchCalendarReader(IBranchCalendarRepository calendars, TimeProvider timeProvider)
{
    public async Task<IReadOnlyDictionary<Guid, BranchOpeningResponse>> ReadAsync(IReadOnlyList<BureauBranch> branches, CancellationToken cancellationToken)
    {
        var ids = branches.Select(branch => branch.Id).ToList();
        var periods = (await calendars.ListPeriodsAsync(ids, cancellationToken)).ToLookup(period => period.BranchId, period => period.ToPeriod());
        var closed = (await calendars.ListClosedDatesAsync(ids, cancellationToken)).ToLookup(date => date.BranchId, date => date.ToClosedDate());
        return branches.ToDictionary(branch => branch.Id, branch => Describe(branch, periods[branch.Id].ToList(), closed[branch.Id].ToList()));
    }

    private BranchOpeningResponse Describe(BureauBranch branch, IReadOnlyList<OpeningPeriod> periods, IReadOnlyList<ClosedDate> closed)
    {
        var calendar = new OpeningCalendar(periods, closed);
        return calendar.MapToResponse(branch.IsActive ? OpeningClock.Read(calendar, branch.TimeZoneId, timeProvider.GetUtcNow()) : OpeningState.Unknown);
    }
}
