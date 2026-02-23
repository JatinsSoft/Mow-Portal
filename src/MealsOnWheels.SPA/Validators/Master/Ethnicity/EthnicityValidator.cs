using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.Shared.Validators.Master.Ethnicity
{
    public class EthnicityValidator : AbstractValidator<EthnicityResponseDto>
    {
        public EthnicityValidator() {
            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Ethnicity name is required")
                .NotEmpty().WithMessage("Ethnicity name is required")
                .MaximumLength(128).WithMessage("Ethnicity name cannot be more than 128 characters.")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Ethnicity name must contain only alphabetic characters.");

        }
    }
}
