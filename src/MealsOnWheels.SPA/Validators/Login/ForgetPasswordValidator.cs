using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Login;

namespace MealsOnWheels.SPA.Validators.Login
{
    public class ForgetPasswordValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordValidator()
        {
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email Id is mandatory.")
                .NotNull().WithMessage("Email Id is mandatory.")
                .Matches(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$").WithMessage("Email Id is invalid.")
                .MaximumLength(100).WithMessage("Email Id cannot be more than 100 characters.");
        }
    }
}
