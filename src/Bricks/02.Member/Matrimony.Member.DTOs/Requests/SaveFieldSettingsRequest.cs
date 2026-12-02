namespace Matrimony.Member.DTOs.Requests;

public sealed record SaveFieldSettingsRequest(string Scope, Guid? ScopeId, IReadOnlyList<FieldSettingRequest> Fields);
