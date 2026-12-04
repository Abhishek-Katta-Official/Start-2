using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestRequestConfiguration : IEntityTypeConfiguration<InterestRequest>
{
    public void Configure(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.ToTable("InterestRequests");
        ConfigureStatusColumns(builder);
        ConfigureTextColumns(builder);
        IgnoreComputed(builder);
        ConfigureChildren(builder);
        ConfigureIndexes(builder);
    }

    private static void ConfigureStatusColumns(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.Property(interest => interest.Status).StoreAsRequiredString(24);
        builder.Property(interest => interest.StatusBeforeReview).StoreAsString(24);
        builder.Property(interest => interest.Source).StoreAsRequiredString(16);
    }

    private static void ConfigureTextColumns(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.Property(interest => interest.InterestNumber).HasMaxLength(20).IsRequired();
        builder.Property(interest => interest.Message).HasMaxLength(InterestMessageRules.AbsoluteMaximumLength);
        builder.Property(interest => interest.ClosureReason).HasMaxLength(500);
        builder.Property(interest => interest.PolicyVersion).HasMaxLength(40).IsRequired();
        builder.Property(interest => interest.IdempotencyKey).HasMaxLength(100);
    }

    private static void IgnoreComputed(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.Ignore(interest => interest.IsSentOnBehalf);
        builder.Ignore(interest => interest.IsAwaitingResponse);
        builder.Ignore(interest => interest.IsOpen);
    }

    private static void ConfigureChildren(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.HasMany(interest => interest.History).WithOne().HasForeignKey(change => change.InterestRequestId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(interest => interest.Replies).WithOne().HasForeignKey(reply => reply.InterestRequestId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(interest => interest.Messages).WithOne().HasForeignKey(message => message.InterestRequestId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(interest => interest.Reminders).WithOne().HasForeignKey(reminder => reminder.InterestRequestId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.HasIndex(interest => interest.InterestNumber).IsUnique();
        builder.HasIndex(interest => new { interest.SenderUserId, interest.ReceiverUserId }).IsUnique().HasFilter(InterestStatusSql.OpenFilter).HasDatabaseName("UX_InterestRequests_OpenPerDirection");
        builder.HasIndex(interest => new { interest.SenderUserId, interest.IdempotencyKey }).IsUnique().HasFilter(InterestStatusSql.IdempotencyFilter);
        builder.HasIndex(interest => new { interest.SenderUserId, interest.Status, interest.SentOn });
        builder.HasIndex(interest => new { interest.ReceiverUserId, interest.Status, interest.SentOn });
        builder.HasIndex(interest => new { interest.Status, interest.ExpiresOn });
    }
}
