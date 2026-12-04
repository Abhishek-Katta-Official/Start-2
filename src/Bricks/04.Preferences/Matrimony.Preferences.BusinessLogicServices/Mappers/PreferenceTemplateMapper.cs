using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceTemplateMapper
{
    public static PreferenceTemplateResponse MapToResponse(this PreferenceTemplate template) =>
        new(template.Id, template.Scope.ToString(), template.ScopeId, template.Name, template.Description, template.IsPublished, template.IsActive, template.PublishedOn, template.Criteria.MapToResponses(false));
}
