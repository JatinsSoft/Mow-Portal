using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.Shared.Validators.Master.SpecialInstructor
{
   
    public class SpecialInstructorValidator : AbstractValidator<SpecialInstructionResponseDto>
    {
        public SpecialInstructorValidator()
        {
            RuleFor(x => x.SplInstName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Please enter special instruction")
                .NotEmpty().WithMessage("Please enter special instruction")
                .MaximumLength(128).WithMessage("Special instruction name cannot be more than 128 characters.");

            RuleFor(x => x.MealId).Cascade(CascadeMode.Stop)
                        .NotNull().WithMessage("Meal Type required.")
                        .Must(ids => ids.Any()).WithMessage("Please select at least one meal type.");
        }
    }
}
