using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class BranchRequestMapper
{
    public static BranchDetails MapToDetails(this CreateBranchRequest request) =>
        Create(request.Name, request.Kind, request.City, request.Address, request.PhoneNumber, request.Email, request.TimeZoneId);

    public static BranchDetails MapToDetails(this UpdateBranchRequest request) =>
        Create(request.Name, request.Kind, request.City, request.Address, request.PhoneNumber, request.Email, request.TimeZoneId);

    public static TransferOrder MapToOrder(this RequestTransferRequest request) =>
        new(request.MemberUserId, request.ToBranchId, BranchText.RequireReason(request.Reason));

    private static BranchDetails Create(string? name, string? kind, string? city, string? address, string? phoneNumber, string? email, string? timeZoneId) =>
        new(
            BranchText.Require(name, "branch name", 150),
            BranchDetailsRules.RequireKind(kind),
            BranchText.Require(city, "city", 100),
            BranchText.Require(address, "address", 300),
            BranchDetailsRules.RequirePhone(phoneNumber),
            BranchDetailsRules.ReadEmail(email),
            BranchDetailsRules.RequireTimeZone(timeZoneId));
}
