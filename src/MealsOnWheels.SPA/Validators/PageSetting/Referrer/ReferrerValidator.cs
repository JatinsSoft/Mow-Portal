using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.SPA.Validators.PageSetting.Referrer
{
    public class ReferrerValidator : AbstractValidator<ReferrerRequestDto>
    {

        public ReferrerValidator()
        {
            RuleFor(x => x.ReferrerName).Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Please enter the referrer's name")
               .NotEmpty().WithMessage("Please enter the referrer's name")
               .MaximumLength(128).WithMessage("Referrer's Name cannot be more than 128 characters.");
        }
    }
}
