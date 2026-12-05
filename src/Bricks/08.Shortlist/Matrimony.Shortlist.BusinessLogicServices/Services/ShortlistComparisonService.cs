using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistComparisonService(
    IShortlistEntryRepository entries,
    ShortlistFeatureReader features,
    ShortlistComparisonContextReader contextReader) : IShortlistComparisonService
{
    public async Task<ShortlistComparisonResponse> CompareAsync(Guid ownerUserId, ShortlistComparisonRequest request, CancellationToken cancellationToken)
    {
        var limits = (await features.ReadAsync(cancellationToken)).EnsureComparisonAllowed();
        var ids = ShortlistComparisonRules.EnsureValidSelection(request.ShortlistItemIds, limits.MaxCandidatesForComparison);
        var found = await entries.ListForOwnerAsync(ownerUserId, ids, cancellationToken);
        var ordered = ids.Select(id => found.FirstOrDefault(entry => entry.Id == id) ?? throw ShortlistErrors.ItemNotFound()).ToList();
        return (await contextReader.ReadAsync(ownerUserId, ordered, limits.MaxCandidatesForComparison, cancellationToken)).MapToComparison();
    }

    public IReadOnlyList<ShortlistComparisonFieldResponse> ListFields() => ShortlistComparisonFields.All.MapToFieldResponses();
}
