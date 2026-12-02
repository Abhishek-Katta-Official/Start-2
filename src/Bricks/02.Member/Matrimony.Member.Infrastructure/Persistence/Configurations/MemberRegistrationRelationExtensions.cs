using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberRegistrationRelationExtensions
{
    public static void MapRelations(this EntityTypeBuilder<MemberRegistration> builder)
    {
        builder.Property(registration => registration.IdempotencyKey).HasMaxLength(100);
        builder.HasOne<MemberSource>().WithMany().HasForeignKey(registration => registration.MemberSourceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(registration => registration.MemberId).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(registration => new { registration.RegisteredByUserId, registration.IdempotencyKey }).IsUnique().HasFilter("[IdempotencyKey] IS NOT NULL");
    }
}
