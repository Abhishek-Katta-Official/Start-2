namespace Matrimony.SharedKernel.Safety;

public sealed record SafetyReportCommand(Guid ReporterUserId, Guid ReportedUserId, string ReportType, string Source, Guid? RelatedResourceId, string? Description);
