using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileScopeConfigurationMapper
{
    public static ProfileScopeConfigurationResponse MapToScopeResponse(this ProfileConfigurationLayers layers, ConfigurationScope scope, Guid? scopeId) =>
        new(
            scope.ToString(),
            scope == ConfigurationScope.Platform ? null : scopeId,
            layers.Own.Select(setting => setting.MapToResponse()).ToList(),
            ProfileFieldConfigurationRules.Resolve(layers.Parents).MapToResponses(),
            ProfileFieldConfigurationRules.Resolve([.. layers.Parents, layers.Own.Select(setting => setting.ToOverride()).ToList()]).MapToResponses(),
            ProfileFieldCatalogue.SectionWeights.ToDictionary(weight => weight.Key.ToString(), weight => weight.Value));
}
