using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class ModerationCaseMappingExtensions
{
    public static EntityTypeBuilder<ModerationCase> MapModerationCaseColumns(this EntityTypeBuilder<ModerationCase> builder)
    {
        builder.Property(moderationCase => moderationCase.CaseType).StoreAsRequiredString(30);
        builder.Property(moderationCase => moderationCase.Severity).StoreAsRequiredString(20);
        builder.Property(moderationCase => moderationCase.Status).StoreAsRequiredString(20);
        builder.Property(moderationCase => moderationCase.ActionTaken).StoreAsString(30);
        builder.Property(moderationCase => moderationCase.ResolutionCode).HasMaxLength(60);
        return builder;
    }

    public static EntityTypeBuilder<ModerationCase> MapModerationCaseIndexes(this EntityTypeBuilder<ModerationCase> builder)
    {
        builder.Property(moderationCase => moderationCase.RestrictedNotes).HasMaxLength(ModerationCase.MaximumNotesLength);
        builder.HasIndex(moderationCase => new { moderationCase.Status, moderationCase.Severity, moderationCase.OpenedOn });
        builder.HasIndex(moderationCase => new { moderationCase.SubjectUserId, moderationCase.CaseType });
        return builder;
    }
}
