using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public static class ShortlistRepositoryExtensions
{
    public static async Task<ShortlistSettings> ReadCurrentAsync(this IShortlistSettingsRepository repository, CancellationToken cancellationToken) =>
        await repository.FindCurrentAsync(cancellationToken) ?? ShortlistSettings.CreateDefault();

    public static async Task<MemberShortlist> RequireOwnedAsync(this IMemberShortlistRepository repository, Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        await repository.FindAsync(shortlistId, cancellationToken) is { } shortlist && shortlist.OwnerUserId == ownerUserId ? shortlist : throw ShortlistErrors.NotFound();

    public static async Task<ShortlistEntry> RequireOwnedAsync(this IShortlistEntryRepository repository, Guid ownerUserId, Guid entryId, CancellationToken cancellationToken) =>
        await repository.FindAsync(entryId, cancellationToken) is { } entry && entry.OwnerUserId == ownerUserId ? entry : throw ShortlistErrors.ItemNotFound();

    public static async Task<ShortlistNote> RequireOwnedAsync(this IShortlistNoteRepository repository, Guid ownerUserId, Guid noteId, CancellationToken cancellationToken) =>
        await repository.FindAsync(noteId, cancellationToken) is { } note && note.OwnerUserId == ownerUserId ? note : throw ShortlistErrors.NoteNotFound();

    public static async Task<ShortlistTag> RequireOwnedAsync(this IShortlistTagRepository repository, Guid ownerUserId, Guid tagId, CancellationToken cancellationToken) =>
        await repository.FindAsync(tagId, cancellationToken) is { } tag && tag.OwnerUserId == ownerUserId ? tag : throw ShortlistErrors.TagNotFound();

    public static async Task<ShortlistReminder> RequireOwnedAsync(this IShortlistReminderRepository repository, Guid ownerUserId, Guid reminderId, CancellationToken cancellationToken) =>
        await repository.FindAsync(reminderId, cancellationToken) is { } reminder && reminder.OwnerUserId == ownerUserId ? reminder : throw ShortlistErrors.ReminderNotFound();
}
