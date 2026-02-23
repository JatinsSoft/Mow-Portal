using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

public class MealTypeValidator : AbstractValidator<MealTypeRequestDto>
{
    public MealTypeValidator()
    {



        RuleFor(x => x.MealCategory)
         .Cascade(CascadeMode.Stop)
         .NotNull().WithMessage("Meal Category is required")
         .NotEmpty().WithMessage("Meal Category is required")
         .MaximumLength(3).WithMessage("Meal Category cannot be more than 3 characters.");


        RuleFor(x => x.MealName)
         .Cascade(CascadeMode.Stop)
         .NotNull().WithMessage("Meal Name is required")
         .NotEmpty().WithMessage("Meal Name is required")
         .MaximumLength(50).WithMessage("Meal Name cannot be more than 50 characters.");

        RuleFor(x => x.ShortName)
           .Cascade(CascadeMode.Stop)
           .NotNull().WithMessage("Short Name is required.")
           .NotEmpty().WithMessage("Please enter the short name")
           .MaximumLength(5).WithMessage("Short Name cannot be more than 5 characters.");


    }
}
