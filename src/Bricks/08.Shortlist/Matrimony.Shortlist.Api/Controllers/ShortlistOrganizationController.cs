using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Shortlist.Api.Controllers;

[ApiController]
[Route("api/shortlists/lists")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Shortlist")]
public sealed class ShortlistOrganizationController(IShortlistNoteService shortlistNoteService, IShortlistTagService shortlistTagService, IShortlistReminderService shortlistReminderService, IShortlistComparisonService shortlistComparisonService) : ControllerBase
{
    [HttpGet("items/{itemId:guid}/notes")]
    public Task<IResult> ListAsync(Guid itemId, CancellationToken cancellationToken) =>
        shortlistNoteService.ListAsync(User.ReadUserId(), itemId, cancellationToken).ToOkAsync();

    [HttpPost("items/{itemId:guid}/notes")]
    public Task<IResult> CreateAsync(Guid itemId, ShortlistNoteRequest request, CancellationToken cancellationToken) =>
        shortlistNoteService.CreateAsync(User.ReadUserId(), User.ReadUserId(), itemId, request, cancellationToken).ToOkAsync();

    [HttpPut("notes/{noteId:guid}")]
    public Task<IResult> UpdateAsync(Guid noteId, ShortlistNoteRequest request, CancellationToken cancellationToken) =>
        shortlistNoteService.UpdateAsync(User.ReadUserId(), User.ReadUserId(), noteId, request, cancellationToken).ToOkAsync();

    [HttpDelete("notes/{noteId:guid}")]
    public Task<IResult> DeleteAsync(Guid noteId, CancellationToken cancellationToken) =>
        shortlistNoteService.DeleteAsync(User.ReadUserId(), User.ReadUserId(), noteId, cancellationToken).ToNoContentAsync();

    [HttpGet("tags")]
    public Task<IResult> ListListsTagsAsync(CancellationToken cancellationToken) =>
        shortlistTagService.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("tags")]
    public Task<IResult> CreateListsTagsAsync(ShortlistTagRequest request, CancellationToken cancellationToken) =>
        shortlistTagService.CreateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("tags/{tagId:guid}")]
    public Task<IResult> UpdateListsTagsAsync(Guid tagId, ShortlistTagRequest request, CancellationToken cancellationToken) =>
        shortlistTagService.UpdateAsync(User.ReadUserId(), tagId, request, cancellationToken).ToOkAsync();

    [HttpDelete("tags/{tagId:guid}")]
    public Task<IResult> DeleteListsTagsAsync(Guid tagId, CancellationToken cancellationToken) =>
        shortlistTagService.DeleteAsync(User.ReadUserId(), tagId, cancellationToken).ToNoContentAsync();

    [HttpPost("items/{itemId:guid}/tags/{tagId:guid}")]
    public Task<IResult> AssignAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken) =>
        shortlistTagService.AssignAsync(User.ReadUserId(), User.ReadUserId(), itemId, tagId, cancellationToken).ToOkAsync();

    [HttpDelete("items/{itemId:guid}/tags/{tagId:guid}")]
    public Task<IResult> UnassignAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken) =>
        shortlistTagService.UnassignAsync(User.ReadUserId(), User.ReadUserId(), itemId, tagId, cancellationToken).ToOkAsync();

    [HttpGet("reminders")]
    public Task<IResult> ListListsRemindersAsync(bool? includeClosed, CancellationToken cancellationToken) =>
        shortlistReminderService.ListAsync(User.ReadUserId(), includeClosed ?? false, cancellationToken).ToOkAsync();

    [HttpPost("items/{itemId:guid}/reminders")]
    public Task<IResult> CreateItemsRemindersAsync(Guid itemId, ShortlistReminderRequest request, CancellationToken cancellationToken) =>
        shortlistReminderService.CreateAsync(User.ReadUserId(), User.ReadUserId(), itemId, request, cancellationToken).ToOkAsync();

    [HttpPut("reminders/{reminderId:guid}")]
    public Task<IResult> UpdateListsRemindersAsync(Guid reminderId, ShortlistReminderRequest request, CancellationToken cancellationToken) =>
        shortlistReminderService.UpdateAsync(User.ReadUserId(), User.ReadUserId(), reminderId, request, cancellationToken).ToOkAsync();

    [HttpPost("reminders/{reminderId:guid}/complete")]
    public Task<IResult> CompleteAsync(Guid reminderId, CancellationToken cancellationToken) =>
        shortlistReminderService.CompleteAsync(User.ReadUserId(), User.ReadUserId(), reminderId, cancellationToken).ToOkAsync();

    [HttpPost("reminders/{reminderId:guid}/dismiss")]
    public Task<IResult> DismissAsync(Guid reminderId, CancellationToken cancellationToken) =>
        shortlistReminderService.DismissAsync(User.ReadUserId(), User.ReadUserId(), reminderId, cancellationToken).ToOkAsync();

    [HttpDelete("reminders/{reminderId:guid}")]
    public Task<IResult> CancelAsync(Guid reminderId, CancellationToken cancellationToken) =>
        shortlistReminderService.CancelAsync(User.ReadUserId(), User.ReadUserId(), reminderId, cancellationToken).ToNoContentAsync();

    [HttpPost("compare")]
    public Task<IResult> CompareAsync(ShortlistComparisonRequest request, CancellationToken cancellationToken) =>
        shortlistComparisonService.CompareAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("compare/fields")]
    public IReadOnlyList<ShortlistComparisonFieldResponse> ListFields() =>
        shortlistComparisonService.ListFields();
}
