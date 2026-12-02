using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberUserIndexExtensions
{
    public static void MapIndexes(this EntityTypeBuilder<MemberUser> builder)
    {
        builder.Property(link => link.InvitationCodeHash).HasMaxLength(128);
        builder.HasIndex(link => new { link.MemberId, link.IdentityUserId }).IsUnique().HasFilter("[Status] <> 'Revoked' AND [IdentityUserId] IS NOT NULL AND [IsDeleted] = 0");
        builder.HasIndex(link => new { link.MemberId, link.IsPrimary, link.Status });
        builder.HasIndex(link => new { link.IdentityUserId, link.Status });
        builder.HasIndex(link => link.InvitationCodeHash).HasFilter("[InvitationCodeHash] IS NOT NULL");
    }
}
