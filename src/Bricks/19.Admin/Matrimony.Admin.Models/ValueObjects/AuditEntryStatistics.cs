namespace Matrimony.Admin.Models.ValueObjects;

public sealed record AuditEntryStatistics(int TotalCount, int ActiveCount, int ArchivedCount);
