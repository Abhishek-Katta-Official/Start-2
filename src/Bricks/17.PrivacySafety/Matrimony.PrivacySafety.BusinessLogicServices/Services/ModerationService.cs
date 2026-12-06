using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class ModerationService(
    IModerationCaseRepository cases,
    ISafetyReportRepository reports,
    ModerationScope scope,
    CaseReportFollower follower,
    ModerationActionTaker actionTaker,
    PrivacySafetyRecorder recorder,
    PrivacySafetyCommitter committer,
    TimeProvider timeProvider) : IModerationService
{
    public const int QueueSize = 200;

    public async Task<IReadOnlyList<ModerationCaseResponse>> ListQueueAsync(string? status, CancellationToken cancellationToken) =>
        (await cases.ListQueueAsync(EnumReader.ReadOptional<ModerationCaseStatus>(status, "Status"), scope.TenantId, QueueSize, cancellationToken))
            .Select(moderationCase => moderationCase.MapToResponse())
            .ToList();

    public async Task<ModerationCaseDetailResponse> OpenAsync(Guid actorUserId, Guid caseId, CancellationToken cancellationToken)
    {
        var moderationCase = await scope.RequireCaseAsync(caseId, cancellationToken);
        var caseReports = await reports.ListByCaseAsync(moderationCase.Id, cancellationToken);
        recorder.Audit(actorUserId, moderationCase.SubjectUserId, "moderation.evidence.view", nameof(ModerationCase), moderationCase.Id);
        await committer.CommitAsync(cancellationToken);
        return moderationCase.MapToDetail(caseReports);
    }

    public async Task<ModerationCaseResponse> AssignAsync(Guid actorUserId, Guid caseId, AssignModerationCaseRequest request, CancellationToken cancellationToken)
    {
        var moderationCase = await scope.RequireCaseAsync(caseId, cancellationToken);
        moderationCase.Assign(request.ModeratorUserId ?? actorUserId);
        await follower.FollowAsync(moderationCase, cancellationToken);
        recorder.Audit(actorUserId, moderationCase.SubjectUserId, "moderation.assign", nameof(ModerationCase), moderationCase.Id, $"Assigned to {moderationCase.AssignedToUserId}");
        await committer.CommitAsync(cancellationToken);
        return moderationCase.MapToResponse();
    }

    public async Task<ModerationCaseResponse> AddNoteAsync(Guid actorUserId, Guid caseId, AddModerationNoteRequest request, CancellationToken cancellationToken)
    {
        var note = TextLimits.Require(request.Note, TextLimits.NoteLength, "Note");
        var moderationCase = await scope.RequireCaseAsync(caseId, cancellationToken);
        moderationCase.AddNote(note, actorUserId, timeProvider.GetUtcNow());
        recorder.Audit(actorUserId, moderationCase.SubjectUserId, "moderation.note", nameof(ModerationCase), moderationCase.Id);
        await committer.CommitAsync(cancellationToken);
        return moderationCase.MapToResponse();
    }

    public async Task<ModerationCaseResponse> TakeActionAsync(Guid actorUserId, Guid caseId, TakeModerationActionRequest request, CancellationToken cancellationToken)
    {
        var moderationCase = await scope.RequireCaseAsync(caseId, cancellationToken);
        await actionTaker.TakeAsync(actorUserId, moderationCase, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return moderationCase.MapToResponse();
    }
}
