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

public sealed class ShortlistTagService(
    IShortlistTagRepository tags,
    IShortlistItemTagRepository itemTags,
    DefaultShortlistTagProvider defaults,
    ShortlistItemLoader loader,
    ShortlistItemReader reader,
    ShortlistFeatureReader features,
    ShortlistJournal journal,
    ShortlistCommitter committer) : IShortlistTagService
{
    public async Task<IReadOnlyList<ShortlistTagResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        (await defaults.EnsureAsync(ownerUserId, cancellationToken)).Select(tag => tag.MapToResponse()).ToList();

    public async Task<ShortlistTagResponse> CreateAsync(Guid ownerUserId, ShortlistTagRequest request, CancellationToken cancellationToken)
    {
        var limits = (await features.ReadAsync(cancellationToken)).EnsureCustomTagsAllowed();
        var existing = await defaults.EnsureAsync(ownerUserId, cancellationToken);
        ShortlistTagRules.EnsureWithinMemberLimit(existing.Count(tag => !tag.IsSystemDefined), limits.MaxTagsPerMember);
        var tag = tags.Add(ShortlistTag.Create(ownerUserId, ShortlistTagRules.EnsureUniqueName(existing, ShortlistTagRules.NormalizeName(request.Name), null), request.Color));
        return await committer.CommitAsync(tag.MapToResponse, cancellationToken);
    }

    public async Task<ShortlistTagResponse> UpdateAsync(Guid ownerUserId, Guid tagId, ShortlistTagRequest request, CancellationToken cancellationToken)
    {
        var tag = await tags.RequireOwnedAsync(ownerUserId, tagId, cancellationToken);
        var existing = await tags.ListForOwnerAsync(ownerUserId, cancellationToken);
        tag.Rename(ShortlistTagRules.EnsureUniqueName(existing, ShortlistTagRules.NormalizeName(request.Name), tag.Id), request.Color);
        return await committer.CommitAsync(tag.MapToResponse, cancellationToken);
    }

    public async Task DeleteAsync(Guid ownerUserId, Guid tagId, CancellationToken cancellationToken)
    {
        var tag = await tags.RequireOwnedAsync(ownerUserId, tagId, cancellationToken);
        ShortlistTagRules.EnsureEditable(tag);
        (await itemTags.ListTrackedForTagAsync(tag.Id, cancellationToken)).ToList().ForEach(itemTags.Remove);
        tags.Remove(tag);
        await committer.CommitAsync(cancellationToken);
    }

    public async Task<ShortlistItemResponse> AssignAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, Guid tagId, CancellationToken cancellationToken)
    {
        var entry = await loader.RequireEditableAsync(ownerUserId, itemId, cancellationToken);
        var tag = await tags.RequireOwnedAsync(ownerUserId, tagId, cancellationToken);
        if (await itemTags.FindAsync(entry.Id, tag.Id, cancellationToken) is null) await AttachAsync(entry, tag, actorUserId, cancellationToken);
        return await reader.ReadItemAsync(entry, false, cancellationToken);
    }

    public async Task<ShortlistItemResponse> UnassignAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, Guid tagId, CancellationToken cancellationToken)
    {
        var entry = await loader.RequireEditableAsync(ownerUserId, itemId, cancellationToken);
        if (await itemTags.FindAsync(entry.Id, tagId, cancellationToken) is { } assignment) await DetachAsync(entry, assignment, actorUserId, cancellationToken);
        return await reader.ReadItemAsync(entry, false, cancellationToken);
    }

    private async Task AttachAsync(ShortlistEntry entry, ShortlistTag tag, Guid actorUserId, CancellationToken cancellationToken)
    {
        var limits = await features.ReadAsync(cancellationToken);
        ShortlistTagRules.EnsureWithinCandidateLimit((await itemTags.ListForEntriesAsync([entry.Id], cancellationToken)).Count, limits.MaxTagsPerCandidate);
        itemTags.Add(ShortlistItemTag.Create(entry, tag, actorUserId));
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.TagAssigned, tag.Name);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task DetachAsync(ShortlistEntry entry, ShortlistItemTag assignment, Guid actorUserId, CancellationToken cancellationToken)
    {
        itemTags.Remove(assignment);
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.TagRemoved);
        await committer.CommitAsync(cancellationToken);
    }
}
