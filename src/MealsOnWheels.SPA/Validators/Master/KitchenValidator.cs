using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;

namespace MealsOnWheels.SPA.Validators.Master
{
    public class KitchenValidator : AbstractValidator<KitchenData>
    {
        public KitchenValidator()
        {
            RuleFor(x => x.KitName).NotEmpty().WithMessage("Please enter the kitchen name.").MaximumLength(128).WithMessage("Kitchen Name cannot exceed 128 characters.");
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop).NotNull().WithMessage("Please enter kitchen email").MaximumLength(128).WithMessage("Email cannot be more than 128 characters.").Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid email format."); 
            RuleFor(x => x.PrimaryCno).NotEmpty().WithMessage("Enter a valid contact number.").Matches(@"^\d{6,12}$").WithMessage("Contact number should contain 6-12 digits");
            RuleFor(x => x.KitAddress).NotEmpty().WithMessage("Please enter the kitchen address.").MaximumLength(256).WithMessage("Kitchen address cannot exceed 256 characters.");
            RuleFor(x => x.Zipcode).NotEmpty().WithMessage("Enter a valid zipcode.").Matches(@"^\d{4,8}$").WithMessage("Zipcode should contain 4 to 8 digits.");
            RuleFor(x => x.CutoffTime).NotNull().WithMessage("Please enter kitchen Cut-Off time.");
            RuleFor(x => x.ForecastCutoffTime).NotNull().WithMessage("Please enter kitchen Forecast Cut-Off time.");
            RuleFor(x => x.CostCenter).NotEmpty().WithMessage("Please enter Cost Center.").MaximumLength(129).WithMessage("Cost Center cannot exceed 129 characters.");
            RuleFor(x => x.DhbNames).NotEmpty().WithMessage("Please select a District.");
            RuleFor(x => x.CityName).NotEmpty().WithMessage("Please select a City.");
            RuleFor(x => x.Status).NotEmpty().WithMessage("Status is required.").MaximumLength(8).WithMessage("Status cannot exceed 8 characters.");
            RuleFor(x => x.DriversNote).NotEmpty().WithMessage("Please enter Driver’s Note");
        }
    }
}
