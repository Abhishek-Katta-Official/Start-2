using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberDeletionRequestIndexExtensions
{
    public static void MapIndexes(this EntityTypeBuilder<MemberDeletionRequest> builder)
    {
        builder.Property(request => request.Remarks).HasMaxLength(500);
        builder.Property(request => request.ReviewRemarks).HasMaxLength(500);
        builder.HasIndex(request => request.MemberId).IsUnique().HasFilter("[Status] IN ('Requested', 'UnderReview', 'Approved') AND [IsDeleted] = 0").HasDatabaseName("IX_MemberDeletionRequests_OpenRequest");
        builder.HasIndex(request => request.Status);
    }
}
