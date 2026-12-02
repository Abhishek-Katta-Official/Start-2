using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileConfigurationService(ProfileFieldConfigurationResolver resolver, ProfileConfigurationAuthority authority, ProfileConfigurationLayerReader layers, ProfileFieldSettingWriter writer, ProfileChangeCommitter committer) : IProfileConfigurationService
{
    public async Task<IReadOnlyList<ProfileFieldResponse>> ListEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        (await resolver.ResolveAsync(tenantId, branchId, cancellationToken)).MapToResponses();

    public async Task<IReadOnlyList<ProfileFieldResponse>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await resolver.ResolveForMemberAsync(memberUserId, cancellationToken)).MapToResponses();

    public async Task<ProfileScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var configurationScope = EnumReader.Read<ConfigurationScope>(scope, "Scope");
        var tenantOfScope = await authority.EnsureAsync(actorUserId, configurationScope, scopeId, cancellationToken);
        return (await layers.ReadAsync(configurationScope, scopeId, tenantOfScope, cancellationToken)).MapToScopeResponse(configurationScope, scopeId);
    }

    public async Task<ProfileScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var configurationScope = EnumReader.Read<ConfigurationScope>(scope, "Scope");
        var tenantOfScope = await authority.EnsureAsync(actorUserId, configurationScope, scopeId, cancellationToken);
        writer.Replace(configurationScope, scopeId, await layers.ReadAsync(configurationScope, scopeId, tenantOfScope, cancellationToken), request.Fields.Select(field => field.MapToOverride()).ToList());
        await committer.CommitAsync(cancellationToken);
        return await ReadScopeAsync(scope, scopeId, actorUserId, cancellationToken);
    }
}
