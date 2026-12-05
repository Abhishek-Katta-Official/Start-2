using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistReminderService(
    IShortlistReminderRepository reminders,
    ShortlistItemLoader loader,
    ShortlistFeatureReader features,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider) : IShortlistReminderService
{
    public async Task<IReadOnlyList<ShortlistReminderResponse>> ListAsync(Guid ownerUserId, bool includeClosed, CancellationToken cancellationToken) =>
        (await reminders.ListForOwnerAsync(ownerUserId, includeClosed, cancellationToken)).Select(reminder => reminder.MapToResponse()).ToList();

    public async Task<ShortlistReminderResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, ShortlistReminderRequest request, CancellationToken cancellationToken)
    {
        var limits = (await features.ReadAsync(cancellationToken)).EnsureRemindersAllowed();
        var entry = await loader.RequireEditableAsync(ownerUserId, itemId, cancellationToken);
        ShortlistReminderRules.EnsureWithinCount((await reminders.CountOpenByEntryAsync([entry.Id], cancellationToken)).GetValueOrDefault(entry.Id), limits.MaxRemindersPerCandidate);
        var reminder = reminders.Add(ShortlistReminder.Schedule(entry, actorUserId, request.MapToDraft(), timeProvider.GetUtcNow()));
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.ReminderCreated);
        return await committer.CommitAsync(reminder.MapToResponse, cancellationToken);
    }

    public async Task<ShortlistReminderResponse> UpdateAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, ShortlistReminderRequest request, CancellationToken cancellationToken)
    {
        (await features.ReadAsync(cancellationToken)).EnsureRemindersAllowed();
        var reminder = await reminders.RequireOwnedAsync(ownerUserId, reminderId, cancellationToken);
        var entry = await loader.RequireEditableAsync(ownerUserId, reminder.ShortlistEntryId, cancellationToken);
        reminder.Reschedule(request.MapToDraft(), timeProvider.GetUtcNow());
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.ReminderUpdated);
        return await committer.CommitAsync(reminder.MapToResponse, cancellationToken);
    }

    public Task<ShortlistReminderResponse> CompleteAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken) =>
        CloseAsync(ownerUserId, actorUserId, reminderId, ShortlistActivityAction.ReminderCompleted, (reminder, now) => reminder.Complete(now), cancellationToken);

    public Task<ShortlistReminderResponse> DismissAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken) =>
        CloseAsync(ownerUserId, actorUserId, reminderId, ShortlistActivityAction.ReminderDismissed, (reminder, now) => reminder.Dismiss(now), cancellationToken);

    public Task CancelAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken) =>
        CloseAsync(ownerUserId, actorUserId, reminderId, ShortlistActivityAction.ReminderCancelled, (reminder, now) => reminder.Cancel(now), cancellationToken);

    private async Task<ShortlistReminderResponse> CloseAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, ShortlistActivityAction action, Action<ShortlistReminder, DateTimeOffset> close, CancellationToken cancellationToken)
    {
        var reminder = await reminders.RequireOwnedAsync(ownerUserId, reminderId, cancellationToken);
        var entry = await loader.RequireAsync(ownerUserId, reminder.ShortlistEntryId, cancellationToken);
        close(reminder, timeProvider.GetUtcNow());
        journal.RecordEntry(entry, actorUserId, action);
        return await committer.CommitAsync(reminder.MapToResponse, cancellationToken);
    }
}
