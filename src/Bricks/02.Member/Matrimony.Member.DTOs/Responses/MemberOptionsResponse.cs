namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberOptionsResponse(IReadOnlyList<string> MemberTypes, IReadOnlyList<string> Statuses, IReadOnlyList<string> RegistrationKinds, IReadOnlyList<string> RegistrationChannels, IReadOnlyList<string> ManagerRelationships, IReadOnlyList<string> AccessScopes, IReadOnlyList<string> ConsentTypes, IReadOnlyList<string> RelationshipTypes, IReadOnlyList<string> DeletionRequestTypes, IReadOnlyList<string> TagCategories, IReadOnlyList<string> ResetPeriods, IReadOnlyList<string> LifecycleActions);
