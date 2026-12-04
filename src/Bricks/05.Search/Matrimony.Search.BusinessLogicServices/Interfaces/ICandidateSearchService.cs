using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ICandidateSearchService
{
    Task<IReadOnlyList<SearchFieldResponse>> ListFiltersAsync(SearchTarget target, CancellationToken cancellationToken);

    Task<SearchFieldOptionsResponse> ListOptionsAsync(SearchTarget target, string fieldCode, CancellationToken cancellationToken);

    Task<SearchValidationResponse> ValidateAsync(SearchTarget target, ExecuteSearchRequest request, CancellationToken cancellationToken);

    Task<SearchResultResponse> ExecuteAsync(SearchTarget target, ExecuteSearchRequest request, CancellationToken cancellationToken);
}
