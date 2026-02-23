using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.SPA.Validators.Master
{
    public class RouteValidator : AbstractValidator<RoutesDto>
    {
        public RouteValidator()
        {

            RuleFor(x => x.RouteName).Cascade(CascadeMode.Stop)
                        .NotNull().WithMessage("Route name is required")
                        .NotEmpty().WithMessage("Route Name is required")
                        .MaximumLength(128).WithMessage("Route Name cannot be more than 128 characters.");
            RuleFor(x => x.KitchenId).Cascade(CascadeMode.Stop)
                  .NotNull().WithMessage("Please select kitchen")
                  .NotEmpty().WithMessage("Kitchen is required")
                  .WithMessage("Kitchen is required");
            RuleFor(x => x.DriverAssciationId).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Please select driver association")
                .NotEmpty().WithMessage("Driver Association is required")
                .WithMessage("Driver Association is required");



        }
    }
}



