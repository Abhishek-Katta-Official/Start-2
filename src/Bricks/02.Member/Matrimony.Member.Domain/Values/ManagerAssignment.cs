using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record ManagerAssignment(Guid ManagerUserId, ManagerRelationship Relationship, ManagerFlags Flags);
