using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.SPA.Validators.Master
{

    public class CityValidator : AbstractValidator<CityResponseDto>
    {
        public CityValidator()
        {
           
            RuleFor(x => x.Name).NotEmpty().WithMessage("Please enter city name.").MaximumLength(128).WithMessage("Kitchen Name cannot exceed 128 characters.");

        }
    }
}
