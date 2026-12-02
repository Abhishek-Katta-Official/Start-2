using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberTagMapper
{
    public static MemberTagResponse MapToResponse(this MemberTag tag) =>
        new(tag.Id, tag.Code, tag.Name, tag.Description, tag.Category.ToString(), tag.IsSystemDefined, tag.IsActive);

    public static IReadOnlyList<MemberTagResponse> MapToResponses(this IEnumerable<MemberTag> tags) => tags.Select(tag => tag.MapToResponse()).ToList();

    public static MemberTagAssignmentResponse MapToResponse(this MemberTagAssignment assignment, IReadOnlyDictionary<Guid, MemberTag> tags) =>
        new(assignment.Id, assignment.MemberTagId, tags.GetValueOrDefault(assignment.MemberTagId)?.Code, tags.GetValueOrDefault(assignment.MemberTagId)?.Name,
            assignment.AssignedOn, assignment.AssignedByUserId, assignment.RemovedOn, assignment.RemovedByUserId);

    public static IReadOnlyList<MemberTagAssignmentResponse> MapToResponses(this IEnumerable<MemberTagAssignment> assignments, IEnumerable<MemberTag> tags)
    {
        var tagsById = tags.ToDictionary(tag => tag.Id);
        return assignments.Select(assignment => assignment.MapToResponse(tagsById)).ToList();
    }
}
