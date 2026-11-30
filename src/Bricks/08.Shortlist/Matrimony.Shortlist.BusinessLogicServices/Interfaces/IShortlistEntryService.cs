using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistEntryService
{
    Task<ShortlistEntryResponse> CreateAsync(CancellationToken cancellationToken);

    Task<ShortlistEntryResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntryResponse>> ListAsync(CancellationToken cancellationToken);

    Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
