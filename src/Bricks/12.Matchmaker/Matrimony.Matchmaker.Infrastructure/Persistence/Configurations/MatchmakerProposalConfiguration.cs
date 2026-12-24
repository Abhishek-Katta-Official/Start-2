using Matrimony.DataLayer.Conventions;
using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerProposalConfiguration : IEntityTypeConfiguration<MatchmakerProposal>
{
    private const string OpenFilter = "[IsDeleted] = 0 AND [Status] = 'Presented'";

    public void Configure(EntityTypeBuilder<MatchmakerProposal> builder)
    {
        builder.ToTable("MatchmakerProposals");
        ConfigureColumns(builder);
        ConfigureIndexes(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<MatchmakerProposal> builder)
    {
        builder.Property(proposal => proposal.Status).StoreAsRequiredString();
        builder.Property(proposal => proposal.Reason).HasMaxLength(500).IsRequired();
        builder.Property(proposal => proposal.AnswerReasonCode).HasMaxLength(40);
        builder.Property(proposal => proposal.AnswerNote).HasMaxLength(500);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<MatchmakerProposal> builder)
    {
        builder.HasIndex(proposal => new { proposal.MemberUserId, proposal.CandidateUserId }).IsUnique().HasFilter(OpenFilter).HasDatabaseName("IX_MatchmakerProposals_OpenCandidate");
        builder.HasIndex(proposal => new { proposal.MemberUserId, proposal.PresentedOn });
        builder.HasIndex(proposal => proposal.CandidateUserId);
        builder.HasIndex(proposal => new { proposal.Status, proposal.ExpiresOn });
    }
}
