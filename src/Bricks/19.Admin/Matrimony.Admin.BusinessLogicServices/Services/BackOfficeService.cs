using Matrimony.Admin.BusinessLogicServices.Helpers;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Mappers;
using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Enums;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.BusinessLogicServices.Services;

public sealed class BackOfficeService(IBackOfficeCaseRepository repository, TimeProvider timeProvider) : IBackOfficeService
{
    public async Task<IReadOnlyList<BackOfficeCaseResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToResponses();

    public async Task<BackOfficeCaseResponse> OpenAsync(OpenBackOfficeCaseRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var backOfficeCase = repository.Add(BackOfficeCase.Open(EnumReader.Read<BackOfficeCaseType>(request.Type, "Case type"), request.MemberUserId, request.Summary, request.Amount, actorUserId));
        await repository.SaveChangesAsync(cancellationToken);
        return backOfficeCase.MapToResponse();
    }

    public async Task<BackOfficeCaseResponse> DecideAsync(Guid id, string decision, DecideBackOfficeCaseRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var backOfficeCase = await repository.RequireAsync(id, cancellationToken);
        backOfficeCase.Decide(EnumReader.Read<BackOfficeCaseStatus>(decision, "Decision"), request.Reason, actorUserId, timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(cancellationToken);
        return backOfficeCase.MapToResponse();
    }
}
