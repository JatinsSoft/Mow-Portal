using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Login;

namespace MealsOnWheels.SPA.Validators.Login
{
    public class LoginValidator : AbstractValidator<LoginModelDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email Id is mandatory.")
                .NotNull().WithMessage("Email Id is mandatory.");

            RuleFor(x => x.Password).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Password is mandatory.")
                .NotNull().WithMessage("Password is mandatory.");
        }
    }
}