using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestHistoryMapper
{
    public static IReadOnlyList<InterestHistoryResponse> MapToHistory(this InterestRequest entity, Guid viewerUserId) =>
        entity.History.OrderBy(change => change.ChangedOn).Select(change => change.MapToResponse(viewerUserId)).ToList();

    public static InterestHistoryResponse MapToResponse(this InterestStatusChange change, Guid viewerUserId) =>
        new(change.PreviousStatus?.ToString(), change.NewStatus.ToString(), DescribeActor(change, viewerUserId), change.ChangedByUserId is null ? change.Reason : null, change.ChangedOn);

    private static string DescribeActor(InterestStatusChange change, Guid viewerUserId) =>
        (change.ChangedByUserId, change.Source) switch
        {
            (null, _) => "System",
            (_, InterestSource.Admin) => "Platform team",
            _ when change.ChangedForUserId == viewerUserId => change.ChangedByUserId == viewerUserId ? "You" : DescribeRepresentative(change.Source, "Your"),
            _ => change.ChangedByUserId == change.ChangedForUserId ? "They" : DescribeRepresentative(change.Source, "Their"),
        };

    private static string DescribeRepresentative(InterestSource? source, string owner) =>
        source == InterestSource.Family ? $"{owner} family" : $"{owner} matchmaker";
}
