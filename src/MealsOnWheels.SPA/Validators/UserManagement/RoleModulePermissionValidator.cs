using FluentValidation;
using MealsOnWheels.SPA.Components.Models.UserManagement;

namespace MealsOnWheels.SPA.Validators.UserManagement
{
    public class RoleModulePermissionValidator : AbstractValidator<RoleModulePermissionResponse>
    {
        public RoleModulePermissionValidator()
        {
            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Role Name is mandatory.")
                .NotNull().WithMessage("Role Name is mandatory.")
                .Matches("^[a-zA-Z0-9]+( [a-zA-Z0-9]+)*$").WithMessage("Role Name must be alphanumeric.")
                .MaximumLength(50).WithMessage("Maximum length for Role Name is 50.");

            RuleFor(x => x.IsActive).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Status is mandatory.")
                .NotNull().WithMessage("Status is mandatory.");

            RuleFor(x => x.Modules).Cascade(CascadeMode.Stop)
                .Must(x => x.Count > 0).WithMessage("No Module or Permission Found.");
           
        }
    }
}