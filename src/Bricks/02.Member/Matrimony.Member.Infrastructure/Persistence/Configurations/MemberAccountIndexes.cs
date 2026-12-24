using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberAccountIndexes
{
    public static void MapIndexes(this EntityTypeBuilder<MemberAccount> builder)
    {
        builder.MapIdentityIndexes();
        builder.HasIndex(member => member.BranchId);
        builder.HasIndex(member => member.MatchmakerId);
        builder.HasIndex(member => new { member.Status, member.MemberType, member.RegisteredOn });
    }

    private static void MapIdentityIndexes(this EntityTypeBuilder<MemberAccount> builder)
    {
        builder.HasIndex(member => member.UserId).IsUnique();
        builder.HasIndex(member => member.PublicId).IsUnique();
        builder.HasIndex(member => member.MemberNumber).IsUnique();
    }
}
