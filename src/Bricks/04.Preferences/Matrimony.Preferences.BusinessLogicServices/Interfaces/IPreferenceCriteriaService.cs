using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPreferenceCriteriaService
{
    Task<PreferenceSetResponse> AddAsync(PreferenceCommand command, PreferenceCriterionRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> UpdateAsync(PreferenceCommand command, Guid criterionId, PreferenceCriterionRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> RemoveAsync(PreferenceCommand command, Guid criterionId, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> SaveBulkAsync(PreferenceCommand command, SavePreferenceCriteriaRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> ApplyTemplateAsync(PreferenceCommand command, Guid templateId, CancellationToken cancellationToken);
}
