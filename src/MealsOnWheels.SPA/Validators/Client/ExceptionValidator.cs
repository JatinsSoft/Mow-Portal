using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Client.Exception;

public class ExceptionDetailsValidator : AbstractValidator<ExceptionDetails>
{
    public ExceptionDetailsValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.");

        RuleFor(x => x.CardId)
            .GreaterThan(0).WithMessage("CardId must be greater than zero.");

        RuleFor(x => x.ExceptionItemDto)
            .NotNull().WithMessage("ExceptionItemDto is required.")
            .SetValidator(new ExceptionItemDtoValidator()!);
    }
    public class ExceptionItemDtoValidator : AbstractValidator<ExceptionItemDto>
    {
        public ExceptionItemDtoValidator()
        {
            RuleFor(x => x.ExceptionItem)
                .NotNull()
                .WithMessage("ExceptionItem is required.")
                .SetValidator(new ExceptionItemRequestDtoValidator());
        }
    }

    public class ExceptionItemRequestDtoValidator : AbstractValidator<ExceptionItemRequestDto>
    {
        public ExceptionItemRequestDtoValidator()
        {
            RuleFor(x => x.ClientId)
                .NotNull()
                .WithMessage("ClientId is required.");

            RuleFor(x => x.MealCategory)
                .NotEmpty()
                .WithMessage("Meal Category is required.");

            RuleFor(x => x.MealTypeId)
                .NotNull()
                .WithMessage("Meal Type is required.");

            RuleFor(x => x.Details)
                .MaximumLength(500)
                .WithMessage("Details must not exceed 500 characters.");

            RuleFor(x => x.ExceptionId)
                .GreaterThan(0)
                .WithMessage("ExceptionId must be greater than 0.");

            RuleForEachDay();
        }


        private void RuleForEachDay()
        {
            When(x => !string.IsNullOrWhiteSpace(x.MealCategory), () =>
            {
                RuleFor(x => x.Monday)
                    .GreaterThan(0)
                    .WithMessage(x => $"{x.MealCategory} cannot be zero.");

                RuleFor(x => x.Tuesday)
                    .GreaterThan(0)
                    .WithMessage(x => $"{x.MealCategory} cannot be zero.");

                RuleFor(x => x.Wednesday)
                    .GreaterThan(0)
                    .WithMessage(x => $"{x.MealCategory} cannot be zero.");

                RuleFor(x => x.Thursday)
                    .GreaterThan(0)
                    .WithMessage(x => $"{x.MealCategory} cannot be zero.");

                RuleFor(x => x.Friday)
                    .GreaterThan(0)
                    .WithMessage(x => $"{x.MealCategory} cannot be zero.");

                
            });
        }
    }
}






