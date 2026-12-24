using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.Domain.Values;

public sealed record BranchDetails(string Name, BranchKind Kind, string City, string Address, string PhoneNumber, string? Email, string TimeZoneId);
