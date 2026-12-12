using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

public abstract class ProfileWorkspaceControllerBase(IProfileEditingService profileEditingService, IProfileLifecycleService profileLifecycleService, IProfileVersionService profileVersionService, IProfileViewService profileViewService, IProfileConfigurationService profileConfigurationService, IProfileMediaService profileMediaService, IProfileDocumentService profileDocumentService) : ControllerBase
{
    protected abstract ProfileTarget Target { get; }

    [HttpGet]
    public Task<IResult> FindAsync(CancellationToken cancellationToken) =>
        profileEditingService.FindAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost]
    public Task<IResult> CreateAsync(CreateProfileRequest request, CancellationToken cancellationToken) =>
        profileEditingService.CreateAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPut("basic")]
    public Task<IResult> SaveBasicAsync(BasicSection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveBasicAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("personal")]
    public Task<IResult> SavePersonalAsync(PersonalSection section, CancellationToken cancellationToken) =>
        profileEditingService.SavePersonalAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("family")]
    public Task<IResult> SaveFamilyAsync(FamilySection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveFamilyAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("career")]
    public Task<IResult> SaveCareerAsync(CareerSection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveCareerAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("lifestyle")]
    public Task<IResult> SaveLifestyleAsync(LifestyleSection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveLifestyleAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("horoscope")]
    public Task<IResult> SaveHoroscopeAsync(HoroscopeSection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveHoroscopeAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("contact")]
    public Task<IResult> SaveContactAsync(ContactSection section, CancellationToken cancellationToken) =>
        profileEditingService.SaveContactAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPost("education")]
    public Task<IResult> AddEducationAsync(EducationSection section, CancellationToken cancellationToken) =>
        profileEditingService.AddEducationAsync(Target.Read(HttpContext), section, cancellationToken).ToOkAsync();

    [HttpPut("education/{educationId:guid}")]
    public Task<IResult> UpdateEducationAsync(Guid educationId, EducationSection section, CancellationToken cancellationToken) =>
        profileEditingService.UpdateEducationAsync(Target.Read(HttpContext), educationId, section, cancellationToken).ToOkAsync();

    [HttpDelete("education/{educationId:guid}")]
    public Task<IResult> RemoveEducationAsync(Guid educationId, CancellationToken cancellationToken) =>
        profileEditingService.RemoveEducationAsync(Target.Read(HttpContext), educationId, cancellationToken).ToOkAsync();

    [HttpPost("submit")]
    public Task<IResult> SubmitAsync(CancellationToken cancellationToken) =>
        profileLifecycleService.SubmitAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("publish")]
    public Task<IResult> PublishAsync(CancellationToken cancellationToken) =>
        profileLifecycleService.PublishAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("unpublish")]
    public Task<IResult> UnpublishAsync(UnpublishProfileRequest request, CancellationToken cancellationToken) =>
        profileLifecycleService.UnpublishAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("archive")]
    public Task<IResult> ArchiveAsync(CancellationToken cancellationToken) =>
        profileLifecycleService.ArchiveAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("versions")]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        profileVersionService.ListAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("versions/{versionNumber:int}/restore")]
    public Task<IResult> RestoreAsync(int versionNumber, CancellationToken cancellationToken) =>
        profileVersionService.RestoreAsync(Target.Read(HttpContext), versionNumber, cancellationToken).ToOkAsync();

    [HttpGet("preview")]
    public Task<IResult> PreviewAsync(CancellationToken cancellationToken) =>
        profileViewService.PreviewAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("configuration")]
    public Task<IResult> ListForMemberAsync(CancellationToken cancellationToken) =>
        profileConfigurationService.ListForMemberAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("photos")]
    public Task<IResult> ListPhotosAsync(CancellationToken cancellationToken) =>
        profileMediaService.ListAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("photos")]
    public Task<IResult> UploadAsync(IFormFile file, [FromForm] string? kind, CancellationToken cancellationToken) =>
        profileMediaService.UploadAsync(Target.Read(HttpContext), file.ToUpload(kind), cancellationToken).ToOkAsync();

    [HttpPut("photos/{mediaId:guid}/visibility")]
    public Task<IResult> ChangeVisibilityAsync(Guid mediaId, MediaVisibilityRequest request, CancellationToken cancellationToken) =>
        profileMediaService.ChangeVisibilityAsync(Target.Read(HttpContext), mediaId, request, cancellationToken).ToOkAsync();

    [HttpPost("photos/{mediaId:guid}/primary")]
    public Task<IResult> SetPrimaryAsync(Guid mediaId, CancellationToken cancellationToken) =>
        profileMediaService.SetPrimaryAsync(Target.Read(HttpContext), mediaId, cancellationToken).ToOkAsync();

    [HttpPost("photos/reorder")]
    public Task<IResult> ReorderAsync(ReorderPhotosRequest request, CancellationToken cancellationToken) =>
        profileMediaService.ReorderAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpDelete("photos/{mediaId:guid}")]
    public Task<IResult> DeleteAsync(Guid mediaId, CancellationToken cancellationToken) =>
        profileMediaService.DeleteAsync(Target.Read(HttpContext), mediaId, cancellationToken).ToOkAsync();

    [HttpGet("documents")]
    public Task<IResult> ListDocumentsAsync(CancellationToken cancellationToken) =>
        profileDocumentService.ListAsync(Target.MemberUserId(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("documents")]
    public Task<IResult> UploadDocumentsAsync(IFormFile file, [FromForm] string? kind, CancellationToken cancellationToken) =>
        profileDocumentService.UploadAsync(Target.Read(HttpContext), file.ToUpload(kind), cancellationToken).ToOkAsync();

    [HttpDelete("documents/{documentId:guid}")]
    public Task<IResult> DeleteDocumentsAsync(Guid documentId, CancellationToken cancellationToken) =>
        profileDocumentService.DeleteAsync(Target.Read(HttpContext), documentId, cancellationToken).ToOkAsync();
}
