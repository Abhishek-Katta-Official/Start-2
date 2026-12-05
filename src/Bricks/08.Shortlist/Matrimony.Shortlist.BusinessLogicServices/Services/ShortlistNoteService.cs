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

public sealed class ShortlistNoteService(
    IShortlistNoteRepository notes,
    ShortlistItemLoader loader,
    ShortlistFeatureReader features,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider) : IShortlistNoteService
{
    public async Task<IReadOnlyList<ShortlistNoteResponse>> ListAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken)
    {
        var entry = await loader.RequireAsync(ownerUserId, itemId, cancellationToken);
        return (await notes.ListForEntryAsync(entry.Id, cancellationToken)).Select(note => note.MapToResponse()).ToList();
    }

    public async Task<ShortlistNoteResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, ShortlistNoteRequest request, CancellationToken cancellationToken)
    {
        var limits = (await features.ReadAsync(cancellationToken)).EnsureNotesAllowed();
        var entry = await loader.RequireEditableAsync(ownerUserId, itemId, cancellationToken);
        ShortlistNoteRules.EnsureWithinCount((await notes.CountByEntryAsync([entry.Id], cancellationToken)).GetValueOrDefault(entry.Id), limits.MaxNotesPerCandidate);
        var note = notes.Add(ShortlistNote.Create(entry, actorUserId, request.Text, limits.NoteMaxLength, timeProvider.GetUtcNow()));
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.NoteCreated);
        return await committer.CommitAsync(note.MapToResponse, cancellationToken);
    }

    public async Task<ShortlistNoteResponse> UpdateAsync(Guid ownerUserId, Guid actorUserId, Guid noteId, ShortlistNoteRequest request, CancellationToken cancellationToken)
    {
        var limits = (await features.ReadAsync(cancellationToken)).EnsureNotesAllowed();
        var note = await notes.RequireOwnedAsync(ownerUserId, noteId, cancellationToken);
        var entry = await loader.RequireEditableAsync(ownerUserId, note.ShortlistEntryId, cancellationToken);
        note.Edit(request.Text, limits.NoteMaxLength, timeProvider.GetUtcNow());
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.NoteUpdated);
        return await committer.CommitAsync(note.MapToResponse, cancellationToken);
    }

    public async Task DeleteAsync(Guid ownerUserId, Guid actorUserId, Guid noteId, CancellationToken cancellationToken)
    {
        var note = await notes.RequireOwnedAsync(ownerUserId, noteId, cancellationToken);
        var entry = await loader.RequireEditableAsync(ownerUserId, note.ShortlistEntryId, cancellationToken);
        notes.Remove(note);
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.NoteDeleted);
        await committer.CommitAsync(cancellationToken);
    }
}
