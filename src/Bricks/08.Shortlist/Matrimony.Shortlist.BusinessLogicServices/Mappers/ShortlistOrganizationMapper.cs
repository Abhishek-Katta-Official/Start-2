using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Mappers;

public static class ShortlistOrganizationMapper
{
    public static ShortlistTagResponse MapToResponse(this ShortlistTag tag) => new(tag.Id, tag.Name, tag.Color, tag.IsSystemDefined);

    public static ShortlistNoteResponse MapToResponse(this ShortlistNote note) =>
        new(note.Id, note.ShortlistEntryId, note.Text, note.AuthorUserId == note.OwnerUserId, note.WrittenOn, note.EditedOn);

    public static ShortlistReminderResponse MapToResponse(this ShortlistReminder reminder) =>
        new(
            reminder.Id,
            reminder.ShortlistEntryId,
            reminder.ShortlistId,
            reminder.ReminderType.ToString(),
            reminder.Title,
            reminder.Description,
            reminder.RemindAtUtc,
            reminder.TimeZoneId,
            reminder.Status.ToString(),
            reminder.SentOn,
            reminder.ClosedOn);

    public static ShortlistActivityResponse MapToResponse(this ShortlistActivity activity) =>
        new(activity.Id, activity.Action.ToString(), activity.ActorUserId == activity.OwnerUserId, activity.Detail, activity.OccurredOn);

    public static ShortlistReminderDraft MapToDraft(this ShortlistReminderRequest request) =>
        new(ShortlistValueParser.Parse(request.ReminderType, ShortlistReminderType.Review), request.Title, request.Description, request.RemindAt, request.TimeZoneId);
}
