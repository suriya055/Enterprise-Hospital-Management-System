using FluentValidation;
using Hospital.Application.Authorization.Requests;

namespace Hospital.Application.Authorization.Validation;

public sealed class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Role code is required.")
            .MaximumLength(64).WithMessage("Role code must not exceed 64 characters.")
            .Matches("^[A-Z0-9_]+$").WithMessage("Role code must contain only uppercase letters, digits, and underscores.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(128).WithMessage("Role name must not exceed 128 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description must not exceed 512 characters.");
    }
}

public sealed class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(128).WithMessage("Role name must not exceed 128 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description must not exceed 512 characters.");
    }
}

public sealed class AssignRolePermissionsRequestValidator : AbstractValidator<AssignRolePermissionsRequest>
{
    public AssignRolePermissionsRequestValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required.");

        RuleFor(x => x.PermissionCodes)
            .NotNull().WithMessage("Permission codes list must not be null.");
    }
}

public sealed class AssignUserRolesRequestValidator : AbstractValidator<AssignUserRolesRequest>
{
    public AssignUserRolesRequestValidator()
    {
        RuleFor(x => x.UserAccountId)
            .NotEmpty().WithMessage("User account ID is required.");

        RuleFor(x => x.RoleCodes)
            .NotNull().WithMessage("Role codes list must not be null.");
    }
}

public sealed class RoleHierarchyRequestValidator : AbstractValidator<RoleHierarchyRequest>
{
    public RoleHierarchyRequestValidator()
    {
        RuleFor(x => x.ParentRoleId)
            .NotEmpty().WithMessage("Parent role ID is required.");

        RuleFor(x => x.ChildRoleId)
            .NotEmpty().WithMessage("Child role ID is required.")
            .NotEqual(x => x.ParentRoleId).WithMessage("A role cannot be its own parent.");
    }
}
