using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistSettingsService
{
    Task<ShortlistSettingsResponse> ReadAsync(CancellationToken cancellationToken);

    Task<ShortlistSettingsResponse> UpdateAsync(ShortlistSettingsRequest request, CancellationToken cancellationToken);
}
