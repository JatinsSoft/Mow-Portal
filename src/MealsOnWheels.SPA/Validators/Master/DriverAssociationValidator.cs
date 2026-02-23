using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;
using System.Globalization;
using System.Text.RegularExpressions;
namespace MealsOnWheels.SPA.Validators.Master
{ 

public class DriverAssociationValidator : AbstractValidator<DriverAssociationRequestDto>
{
        public DriverAssociationValidator()
        {
            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
         .NotNull().WithMessage("Please enter Driver Association Name")
         .NotEmpty().WithMessage("Please enter Driver Association Name")
         .MaximumLength(128).WithMessage("Driver Association Name cannot be more than 128 characters.");
            RuleFor(x => x.DeliveryCost)
                        .Cascade(CascadeMode.Stop)
                        .NotNull().WithMessage("Please enter Delivery Cost")
                        .GreaterThanOrEqualTo(0).WithMessage("Please enter Delivery Cost")
                        .Must(IsValidDeliveryCost).WithMessage("Only numeric values with up to 2 decimal places are allowed and a maximum of 20 digits.");
            RuleFor(x => x.Driver1Name).Cascade(CascadeMode.Stop)
              .NotNull().WithMessage("Please enter Driver Name")
              .NotEmpty().WithMessage("Please enter Driver Name")
              .MaximumLength(128).WithMessage("Driver Name cannot be more than 128 characters.");
            RuleFor(x => x.Driver1ContactNo).Cascade(CascadeMode.Stop)
         .NotNull().WithMessage("Contact number should contain 6-12 digits")
         .NotEmpty().WithMessage("Contact number should contain 6-12 digits")
         .Matches(@"^\d{6,12}$").WithMessage("Contact number should contain between 6 and 12 digits")
         .Matches(@"^\d+$").WithMessage("Primary Contact must contain only numbers.");
            RuleFor(x => x.Driver1Email).Cascade(CascadeMode.Stop)
         .NotNull().WithMessage("Please enter Email")
         .NotEmpty().WithMessage("Please enter Email")
         .MaximumLength(254).WithMessage("Email cannot be more than 254 characters")
         .EmailAddress().WithMessage("Please enter a valid Email address")
         .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid email format.");
        }
     
        private static bool IsValidDeliveryCost(decimal? value)
        {
            if (value == null)
                return true;
           
            var str = value.Value.ToString("0.################################################################", CultureInfo.InvariantCulture);
            return Regex.IsMatch(str, @"^\d{1,12}(\.\d{1,20})?$");
        }

    }
}
