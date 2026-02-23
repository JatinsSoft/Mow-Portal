using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;
namespace MealsOnWheels.SPA.Validators.Master
{
    public class ExitReasonsValidator : AbstractValidator<ExitReasonsData>
    {
        public ExitReasonsValidator()
        {
            RuleFor(x => x.ExitReason).NotEmpty().WithMessage("Please enter Exit Reason.").MaximumLength(128).WithMessage("Exit Reason cannot exceed 128 characters.");
        }
    }
}
