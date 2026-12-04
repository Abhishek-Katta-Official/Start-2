using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestReplyConfiguration : IEntityTypeConfiguration<InterestReply>
{
    public void Configure(EntityTypeBuilder<InterestReply> builder)
    {
        builder.ToTable("InterestResponses");
        builder.Property(reply => reply.ReplyType).StoreAsRequiredString(24);
        builder.Property(reply => reply.Message).HasMaxLength(InterestMessageRules.AbsoluteMaximumLength);
        builder.Property(reply => reply.ReasonCode).HasMaxLength(40);
        builder.HasIndex(reply => new { reply.InterestRequestId, reply.RespondedOn });
    }
}
