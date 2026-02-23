using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters;
using System.Text.RegularExpressions;

namespace MealsOnWheels.SPA.Validators.Master
{
    public class DhbValidator : AbstractValidator<DhbDto>
    {
        public DhbValidator()
        {
            RuleFor(x => x.DhbName).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("District name is required")
                 .NotEmpty().WithMessage("District name is required")
                 .MaximumLength(128).WithMessage("District name cannot be more than 128 characters.");
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Email is required")
                 .NotEmpty().WithMessage("Email is required")
                 .MaximumLength(128).WithMessage("Email cannot be more than 128 characters.")
                 .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid email format.");
            RuleFor(x => x.Address).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Address is required")
                 .NotEmpty().WithMessage("Address is required")
                 .MaximumLength(256).WithMessage("cannot be more than 256 characters.");

            RuleFor(x => x.PrimaryCno)
                        .Cascade(CascadeMode.Stop)
                        .NotNull().WithMessage("Contact number should contain 6-12 digits")
                        .NotEmpty().WithMessage("Contact number should contain 6-12 digits")
                        .Length(6, 12).WithMessage("Contact number should contain 6-12 digits")
                        .Matches(@"^\d{6,12}$").WithMessage("Contact number should contain 6-12 digits")
                        .Must(IsNotAllZeros).WithMessage("Contact number should contain 6-12 digits");

            RuleFor(x => x.AlternateCno)
                        .Cascade(CascadeMode.Stop)
                        .NotNull().WithMessage("Contact number should contain 6-12 digits")
                        .NotEmpty().WithMessage("Contact number should contain 6-12 digits")
                        .Length(6, 12).WithMessage("Contact number should contain 6-12 digits")
                        .Matches(@"^\d{6,12}$").WithMessage("Contact number should contain 6-12 digits")
                        .Must(IsNotAllZeros).WithMessage("Contact number should contain 6-12 digits");

            RuleFor(x => x.CityId).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Please select city")
                 .NotEmpty().WithMessage("City is required")
                 .WithMessage("City is required");
 
            RuleFor(x => x.Zipcode).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Zipcode should contain 4-8 digits")
                .NotEmpty().WithMessage("Zipcode should contain 4-8 digits")
                .Length(4,8).WithMessage("Zipcode should contain 4-8 digits")
                .Matches(@"^\d{4,8}$").WithMessage("Zipcode should contain 4-8 digits");
        }
        private static bool IsNotAllZeros(string contactNumber)
        {
            if (string.IsNullOrWhiteSpace(contactNumber))
                return false;

            // Precompiled regex avoids security hotspot issues
            var allZerosRegex = new Regex(@"^0+$", RegexOptions.Compiled);
            return !allZerosRegex.IsMatch(contactNumber);
        }
    }
}
