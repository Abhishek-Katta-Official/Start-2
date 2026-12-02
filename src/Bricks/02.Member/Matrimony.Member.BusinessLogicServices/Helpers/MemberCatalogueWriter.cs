using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberCatalogueWriter(IMemberRegistrationRepository registrations, IMemberTagRepository tags)
{
    public async Task<MemberSource> CreateSourceAsync(SaveSourceRequest request, CancellationToken cancellationToken)
    {
        if (await registrations.FindSourceByCodeAsync(request.Code, cancellationToken) is not null) throw RecordErrors.CodeTaken();
        var source = registrations.Add(MemberSource.Create(request.Code, request.Name, request.Description, request.DisplayOrder));
        source.Update(request.Name, request.Description, request.DisplayOrder, request.IsActive);
        return source;
    }

    public async Task<MemberSource> UpdateSourceAsync(Guid sourceId, SaveSourceRequest request, CancellationToken cancellationToken)
    {
        var source = await registrations.FindSourceAsync(sourceId, cancellationToken) ?? throw MemberErrors.NotFound();
        source.Update(request.Name, request.Description, request.DisplayOrder, request.IsActive);
        return source;
    }

    public async Task<MemberTag> CreateTagAsync(SaveTagRequest request, CancellationToken cancellationToken)
    {
        if (await tags.FindTagByCodeAsync(request.Code, cancellationToken) is not null) throw RecordErrors.CodeTaken();
        var tag = tags.Add(MemberTag.Create(request.Code, request.Name, request.Description, EnumReader.Read<MemberTagCategory>(request.Category, "Category")));
        tag.Update(request.Name, request.Description, tag.Category, request.IsActive);
        return tag;
    }

    public async Task<MemberTag> UpdateTagAsync(Guid tagId, SaveTagRequest request, CancellationToken cancellationToken)
    {
        var tag = await tags.FindTagAsync(tagId, cancellationToken) ?? throw MemberErrors.NotFound();
        tag.Update(request.Name, request.Description, EnumReader.Read<MemberTagCategory>(request.Category, "Category"), request.IsActive);
        return tag;
    }
}
