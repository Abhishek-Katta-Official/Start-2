using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistSettingsService(IShortlistSettingsRepository repository) : IShortlistSettingsService
{
    public async Task<ShortlistSettingsResponse> ReadAsync(CancellationToken cancellationToken) =>
        (await repository.ReadCurrentAsync(cancellationToken)).MapToResponse();

    public async Task<ShortlistSettingsResponse> UpdateAsync(ShortlistSettingsRequest request, CancellationToken cancellationToken)
    {
        var settings = await repository.FindCurrentAsync(cancellationToken) ?? repository.Add(ShortlistSettings.CreateDefault());
        settings.Update(request.FreeLimit, request.PaidLimit, request.MaxShortlists);
        await repository.SaveChangesAsync(cancellationToken);
        return settings.MapToResponse();
    }
}
