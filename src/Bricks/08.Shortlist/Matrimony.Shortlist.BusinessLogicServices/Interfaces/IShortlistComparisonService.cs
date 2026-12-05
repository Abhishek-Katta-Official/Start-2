using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistComparisonService
{
    Task<ShortlistComparisonResponse> CompareAsync(Guid ownerUserId, ShortlistComparisonRequest request, CancellationToken cancellationToken);

    IReadOnlyList<ShortlistComparisonFieldResponse> ListFields();
}
