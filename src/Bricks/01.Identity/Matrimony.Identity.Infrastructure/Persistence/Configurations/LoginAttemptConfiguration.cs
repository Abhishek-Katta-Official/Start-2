using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class LoginAttemptConfiguration : IEntityTypeConfiguration<LoginAttempt>
{
    public void Configure(EntityTypeBuilder<LoginAttempt> builder)
    {
        builder.ToTable("LoginAttempts");
        MapColumns(builder);
        builder.HasIndex(attempt => new { attempt.Identifier, attempt.AttemptedOn });
        builder.HasIndex(attempt => new { attempt.UserId, attempt.AttemptedOn });
    }

    private static void MapColumns(EntityTypeBuilder<LoginAttempt> builder)
    {
        builder.Property(attempt => attempt.Identifier).HasMaxLength(255).IsRequired();
        builder.Property(attempt => attempt.Method).HasMaxLength(20).IsRequired();
        builder.Property(attempt => attempt.FailureReason).HasMaxLength(50);
        builder.Property(attempt => attempt.IpAddress).HasMaxLength(64);
        builder.Property(attempt => attempt.UserAgent).HasMaxLength(500);
    }
}
