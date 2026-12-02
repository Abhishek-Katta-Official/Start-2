using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record OperationRule(string PermissionCode, MemberAccessScope? ManagerScope);
