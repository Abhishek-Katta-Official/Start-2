using Matrimony.Admin.BusinessLogicServices.Helpers;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Mappers;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.History;

namespace Matrimony.Admin.BusinessLogicServices.Services;

public sealed class FieldChangeHistoryService(IFieldChangeRecordRepository repository, IFieldChangeReverter reverter, StaffMemberGuard staffGuard, TimeProvider timeProvider)
    : IFieldChangeHistoryService
{
    public async Task<IReadOnlyList<FieldChangeResponse>> ListAsync(FieldChangeHistoryRequest request, CancellationToken cancellationToken) =>
        (await repository.ListAsync(request.MapToQuery(), cancellationToken)).MapToResponses();

    public async Task<IReadOnlyList<FieldChangeResponse>> ListForStaffAsync(Guid staffUserId, FieldChangeHistoryRequest request, CancellationToken cancellationToken)
    {
        var records = await repository.ListAsync(request.MapToQuery() with { Take = FieldChangeMapper.MaximumTake }, cancellationToken);
        var covered = await staffGuard.ListCoveredAsync(staffUserId, records.Select(record => record.SubjectUserId), cancellationToken);
        return records.Where(record => covered.Contains(record.SubjectUserId)).Take(request.MapToQuery().Take).MapToResponses();
    }

    public async Task<FieldChangeResponse> RevertAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken)
    {
        var record = await repository.RequireAsync(id, cancellationToken);
        await staffGuard.RequireAsync(actorUserId, record.SubjectUserId, "MEMBER.HISTORY.REVERT", cancellationToken);
        record.MarkReverted(actorUserId, timeProvider.GetUtcNow());
        await reverter.RevertAsync(record.ToFieldChange(), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return record.MapToResponse();
    }
}
