using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData.Client;

namespace MealsOnWheels.SPA.Validators.Client
{
    public class SmartqSubscriptionItemValidator : AbstractValidator<MealSubscriptionItemDto>
    {
        public SmartqSubscriptionItemValidator()
        {
            RuleFor(x => x.ClientId).NotNull().WithMessage("ClientId is required.");
            RuleFor(x => x.MealCategory).NotNull().NotEmpty().WithMessage("MealCategory is required.");
            RuleFor(x => x.MealTypeId).NotNull().WithMessage("MealTypeId is required.");
            RuleFor(x => x.SpecialInstructionIds).MaximumLength(100).WithMessage("SpecialInstructionIds cannot exceed 100 characters.");
            RuleFor(x => x.Details).NotNull().WithMessage("Details are required.");
            RuleFor(x => x.Monday).InclusiveBetween(0, 1).WithMessage("Monday must be 0 or 1.");
            RuleFor(x => x.Tuesday).InclusiveBetween(0, 1).WithMessage("Tuesday must be 0 or 1.");
            RuleFor(x => x.Wednesday).InclusiveBetween(0, 1).WithMessage("Wednesday must be 0 or 1.");
            RuleFor(x => x.Thursday).InclusiveBetween(0, 1).WithMessage("Thursday must be 0 or 1.");
            RuleFor(x => x.Friday).InclusiveBetween(0, 1).WithMessage("Friday must be 0 or 1.");
            RuleFor(x => x.Saturday).InclusiveBetween(0, 1).WithMessage("Saturday must be 0 or 1.");
            RuleFor(x => x.Sunday).InclusiveBetween(0, 1).WithMessage("Sunday must be 0 or 1.");
            RuleFor(x => x.CustomId).NotNull().NotEmpty().WithMessage("CustomId is required.");
        }
    }
}
