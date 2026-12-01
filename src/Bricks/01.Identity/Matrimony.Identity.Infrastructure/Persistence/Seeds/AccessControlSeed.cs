using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Infrastructure.Persistence.Seeds;

public static class AccessControlSeed
{
    public static IEnumerable<object> Permissions() => PermissionCatalogue.All.Select(permission => new
    {
        permission.Id,
        permission.Code,
        permission.Name,
        permission.ModuleCode,
        permission.Resource,
        permission.Action,
        permission.Description,
        IsSystemPermission = true,
        permission.IsHighPrivilege,
        IsActive = true,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    });

    public static IEnumerable<object> Roles() => RoleCatalogue.All.Select(role => new
    {
        role.Id,
        role.Code,
        role.Name,
        Description = role.Description,
        ScopeType = role.Scope,
        IsSystemRole = true,
        IsActive = true,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    });

    public static IEnumerable<object> RolePermissions() => RoleCatalogue.All.SelectMany(role => role.PermissionCodes.Distinct().Select(code => new
    {
        Id = DeterministicId.From("role-permission", $"{role.Code}:{code}"),
        RoleId = role.Id,
        PermissionId = DeterministicId.From("permission", code),
        AssignedOn = SeedIdentifiers.SeededOn,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    }));

    public static IEnumerable<object> StaffAssignments() => StaffSeed.Members.Select(staff => new
    {
        Id = DeterministicId.From("assignment", staff.UserId.ToString()),
        UserId = staff.UserId,
        RoleId = DeterministicId.From("role", staff.RoleCode),
        ScopeType = staff.BranchId is null ? RoleScope.Platform : RoleScope.Branch,
        TenantId = staff.BranchId is null ? (Guid?)null : SeedIdentifiers.SriLakshmiTenant,
        BranchId = staff.BranchId,
        AssignedOn = SeedIdentifiers.SeededOn,
        IsActive = true,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    });

    public static IEnumerable<object> StaffTenantAccess() => StaffSeed.Members.Where(staff => staff.BranchId is not null).Select(staff => new
    {
        Id = DeterministicId.From("tenant-access", staff.UserId.ToString()),
        UserId = staff.UserId,
        TenantId = SeedIdentifiers.SriLakshmiTenant,
        BranchId = staff.BranchId,
        AccessType = RoleScope.Branch,
        Status = TenantAccessStatus.Active,
        IsDefault = true,
        GrantedOn = SeedIdentifiers.SeededOn,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    });

    public static IEnumerable<object> StaffContacts() => StaffSeed.Members.Select(staff => new
    {
        Id = DeterministicId.From("contact", staff.UserId.ToString()),
        UserId = staff.UserId,
        ContactType = ContactType.Phone,
        CountryCode = "+91",
        ContactValue = staff.Phone,
        NormalizedValue = staff.Phone,
        IsPrimary = true,
        IsVerified = true,
        VerifiedOn = SeedIdentifiers.SeededOn,
        IsLoginEnabled = true,
        IsActive = true,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false
    });
}
