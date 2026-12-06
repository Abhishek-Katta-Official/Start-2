using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class DataSubjectRequestMappingExtensions
{
    public static EntityTypeBuilder<DataSubjectRequest> MapDataSubjectRequestColumns(this EntityTypeBuilder<DataSubjectRequest> builder)
    {
        builder.Property(request => request.RequestType).StoreAsRequiredString(30);
        builder.Property(request => request.Status).StoreAsRequiredString(20);
        builder.Property(request => request.Details).HasMaxLength(2000);
        builder.Property(request => request.VerificationReference).HasMaxLength(300);
        builder.Property(request => request.DecisionReason).HasMaxLength(500);
        return builder;
    }

    public static EntityTypeBuilder<DataSubjectRequest> MapDataSubjectRequestIndexes(this EntityTypeBuilder<DataSubjectRequest> builder)
    {
        builder.HasIndex(request => new { request.SubjectUserId, request.RequestType, request.Status });
        builder.HasIndex(request => new { request.Status, request.DueOn });
        return builder;
    }
}
