using FluentValidation;
using MealsOnWheels.SPA.Components.Models.UserManagement;
namespace MealsOnWheels.SPA.Validators.UserManagement
{
    public class UserManagementValidator: AbstractValidator<UserDetailsData>
    {
        public UserManagementValidator()
        {
            RuleFor(user => user.FullName).NotEmpty().WithMessage("Please enter Full Name").MaximumLength(50).WithMessage("Full Name cannot exceed 50 characters");
            RuleFor(user => user.Email).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please enter a valid email.")
                                       .MaximumLength(128).WithMessage("Email cannot be more than 128 characters.")
                                       .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid email format.");
            RuleFor(user => user.Password).NotEmpty().WithMessage("Please enter a valid password.").MinimumLength(8).WithMessage("Password must be at least 8 characters.")
    .MaximumLength(200).WithMessage("Password cannot be more than 200 characters.")
    .Must(password =>
    {
        if (password == null) return false;
        int conditionsMet = 0;
        conditionsMet += password.Any(char.IsLower) switch { true => 1, false => 0 };
        conditionsMet += password.Any(char.IsUpper) switch { true => 1, false => 0 };
        conditionsMet += password.Any(char.IsDigit) switch { true => 1, false => 0 };
        conditionsMet += password.Any(c => !char.IsLetterOrDigit(c)) switch { true => 1, false => 0 };
        return conditionsMet >= 2;
    })
    .WithMessage("Password must contain at least two of the following: lowercase letter, uppercase letter, digit, or special character.");
            RuleFor(user => user.RoleId).NotEmpty().WithMessage("Please select a user type");
        }
    }
}
