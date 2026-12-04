using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPreferenceTemplateService
{
    Task<IReadOnlyList<PreferenceTemplateResponse>> ListAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<PreferenceTemplateResponse> FindAsync(Guid templateId, Guid actorUserId, CancellationToken cancellationToken);

    Task<PreferenceTemplateResponse> CreateAsync(PreferenceTemplateRequest request, Guid actorUserId, CancellationToken cancellationToken);

    Task<PreferenceTemplateResponse> UpdateAsync(Guid templateId, PreferenceTemplateRequest request, Guid actorUserId, CancellationToken cancellationToken);

    Task<PreferenceTemplateResponse> PublishAsync(Guid templateId, Guid actorUserId, CancellationToken cancellationToken);
}
