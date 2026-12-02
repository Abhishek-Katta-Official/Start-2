using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberStatusHistoryRelationExtensions
{
    public static void MapRelations(this EntityTypeBuilder<MemberStatusHistory> builder)
    {
        builder.HasOne<MemberAccount>().WithMany().HasForeignKey(history => history.MemberId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(history => new { history.MemberId, history.ChangedOn });
    }
}
