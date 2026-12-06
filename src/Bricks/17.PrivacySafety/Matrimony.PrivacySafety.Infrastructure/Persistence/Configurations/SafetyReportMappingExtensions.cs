using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class SafetyReportMappingExtensions
{
    public static EntityTypeBuilder<SafetyReport> MapSafetyReportColumns(this EntityTypeBuilder<SafetyReport> builder)
    {
        builder.Property(report => report.ReportType).StoreAsRequiredString(30);
        builder.Property(report => report.Source).StoreAsRequiredString(20);
        builder.Property(report => report.Status).StoreAsRequiredString(20);
        builder.Property(report => report.Severity).StoreAsRequiredString(20);
        builder.Property(report => report.Description).HasMaxLength(SafetyReportRules.MaximumDescriptionLength);
        return builder;
    }

    public static EntityTypeBuilder<SafetyReport> MapSafetyReportIndexes(this EntityTypeBuilder<SafetyReport> builder)
    {
        builder.Property(report => report.EvidenceReferences).HasMaxLength(SafetyReportRules.MaximumEvidenceReferences * (SafetyReportRules.MaximumEvidenceReferenceLength + 1));
        builder.HasIndex(report => new { report.ReporterUserId, report.SubmittedOn });
        builder.HasIndex(report => report.ModerationCaseId);
        return builder;
    }
}
