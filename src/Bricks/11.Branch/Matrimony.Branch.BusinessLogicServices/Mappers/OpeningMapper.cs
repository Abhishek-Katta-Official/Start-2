using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using System.Globalization;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class OpeningMapper
{
    private const string TimeFormat = "HH:mm";

    public static BranchOpeningResponse MapToResponse(this OpeningCalendar calendar, OpeningState state) =>
        new(state.IsOpen, state.ChangesOn, calendar.Periods.OrderBy(period => period.Day).ThenBy(period => period.OpensAt).Select(MapPeriod).ToList(), calendar.ClosedDates.Select(closed => new ClosedDateResponse(closed.Date, closed.Reason)).ToList());

    public static OpeningCalendar MapToCalendar(this SaveHoursRequest request) =>
        new((request.Periods ?? []).Select(MapPeriod).ToList(), (request.ClosedDates ?? []).Select(closed => new ClosedDate(closed.Date, BranchText.Require(closed.Reason, "name of the closed date", 100))).ToList());

    private static OpeningPeriodResponse MapPeriod(OpeningPeriod period) =>
        new(period.Day.ToString(), period.OpensAt.ToString(TimeFormat, CultureInfo.InvariantCulture), period.ClosesAt.ToString(TimeFormat, CultureInfo.InvariantCulture));

    private static OpeningPeriod MapPeriod(OpeningPeriodRequest period) =>
        new(ReadDay(period.Day), ReadTime(period.OpensAt), ReadTime(period.ClosesAt));

    private static DayOfWeek ReadDay(string? day) =>
        Enum.TryParse<DayOfWeek>(day, true, out var value) && Enum.IsDefined(value) ? value : throw BranchErrors.Invalid("day_unknown", "Choose a day of the week.");

    private static TimeOnly ReadTime(string? time) =>
        TimeOnly.TryParseExact(time, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? value : throw BranchErrors.Invalid("time_invalid", "Write times as hours and minutes, for example 09:30.");
}
