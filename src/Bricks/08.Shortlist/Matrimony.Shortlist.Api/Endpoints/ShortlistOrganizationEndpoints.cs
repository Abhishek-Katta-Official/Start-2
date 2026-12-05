using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistOrganizationEndpoints
{
    public static void MapShortlistOrganizationEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapShortlistNoteEndpoints();
        lists.MapShortlistTagEndpoints();
        lists.MapShortlistTagAssignmentEndpoints();
        lists.MapShortlistReminderEndpoints();
        lists.MapShortlistComparisonEndpoints();
    }

    private static void MapShortlistNoteEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapGet("/items/{itemId:guid}/notes", (Guid itemId, ClaimsPrincipal user, IShortlistNoteService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), itemId, cancellationToken).ToOkAsync());
        lists.MapPost("/items/{itemId:guid}/notes", (Guid itemId, ShortlistNoteRequest request, ClaimsPrincipal user, IShortlistNoteService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), user.ReadUserId(), itemId, request, cancellationToken).ToOkAsync());
        lists.MapPut("/notes/{noteId:guid}", (Guid noteId, ShortlistNoteRequest request, ClaimsPrincipal user, IShortlistNoteService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), user.ReadUserId(), noteId, request, cancellationToken).ToOkAsync());
        lists.MapDelete("/notes/{noteId:guid}", (Guid noteId, ClaimsPrincipal user, IShortlistNoteService service, CancellationToken cancellationToken) =>
            service.DeleteAsync(user.ReadUserId(), user.ReadUserId(), noteId, cancellationToken).ToNoContentAsync());
    }

    private static void MapShortlistTagEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapGet("/tags", (ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        lists.MapPost("/tags", (ShortlistTagRequest request, ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        lists.MapPut("/tags/{tagId:guid}", (Guid tagId, ShortlistTagRequest request, ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), tagId, request, cancellationToken).ToOkAsync());
        lists.MapDelete("/tags/{tagId:guid}", (Guid tagId, ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.DeleteAsync(user.ReadUserId(), tagId, cancellationToken).ToNoContentAsync());
    }

    private static void MapShortlistTagAssignmentEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapPost("/items/{itemId:guid}/tags/{tagId:guid}", (Guid itemId, Guid tagId, ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.AssignAsync(user.ReadUserId(), user.ReadUserId(), itemId, tagId, cancellationToken).ToOkAsync());
        lists.MapDelete("/items/{itemId:guid}/tags/{tagId:guid}", (Guid itemId, Guid tagId, ClaimsPrincipal user, IShortlistTagService service, CancellationToken cancellationToken) =>
            service.UnassignAsync(user.ReadUserId(), user.ReadUserId(), itemId, tagId, cancellationToken).ToOkAsync());
    }

    private static void MapShortlistReminderEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapGet("/reminders", (bool? includeClosed, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), includeClosed ?? false, cancellationToken).ToOkAsync());
        lists.MapPost("/items/{itemId:guid}/reminders", (Guid itemId, ShortlistReminderRequest request, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), user.ReadUserId(), itemId, request, cancellationToken).ToOkAsync());
        lists.MapPut("/reminders/{reminderId:guid}", (Guid reminderId, ShortlistReminderRequest request, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), user.ReadUserId(), reminderId, request, cancellationToken).ToOkAsync());
        lists.MapShortlistReminderLifecycleEndpoints();
    }

    private static void MapShortlistReminderLifecycleEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapPost("/reminders/{reminderId:guid}/complete", (Guid reminderId, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.CompleteAsync(user.ReadUserId(), user.ReadUserId(), reminderId, cancellationToken).ToOkAsync());
        lists.MapPost("/reminders/{reminderId:guid}/dismiss", (Guid reminderId, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.DismissAsync(user.ReadUserId(), user.ReadUserId(), reminderId, cancellationToken).ToOkAsync());
        lists.MapDelete("/reminders/{reminderId:guid}", (Guid reminderId, ClaimsPrincipal user, IShortlistReminderService service, CancellationToken cancellationToken) =>
            service.CancelAsync(user.ReadUserId(), user.ReadUserId(), reminderId, cancellationToken).ToNoContentAsync());
    }

    private static void MapShortlistComparisonEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapPost("/compare", (ShortlistComparisonRequest request, ClaimsPrincipal user, IShortlistComparisonService service, CancellationToken cancellationToken) =>
            service.CompareAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        lists.MapGet("/compare/fields", (IShortlistComparisonService service) => service.ListFields());
    }
}
