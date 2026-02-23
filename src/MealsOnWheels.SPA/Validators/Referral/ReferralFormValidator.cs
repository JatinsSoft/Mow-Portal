using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Referral;
using System.Text.RegularExpressions;

namespace MealsOnWheels.SPA.Validators.Referral
{
    public class ReferralFormValidator : AbstractValidator<ReferralFormDto>
    {

        public ReferralFormValidator()
        {
            RuleFor(x => x.Title).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a title");

            RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter the first name");

            RuleFor(x => x.LastName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter the surname");

            RuleFor(x => x.AddressLine1).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter the address line 1");

            RuleFor(x => x.City).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a city");

            RuleFor(x => x.Zipcode).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter the postcode.")
             .Must((model, value) =>
             {
                 if (string.IsNullOrWhiteSpace(value))
                     return false; // NotEmpty already ensures this

                 try
                 {
                     return Regex.IsMatch(
                         value,
                         @"^\d{4,8}$",
                         RegexOptions.None,
                         TimeSpan.FromMilliseconds(200)  // timeout
                     );
                 }
                 catch (RegexMatchTimeoutException)
                 {
                     return false;
                 }
             }).WithMessage("Enter a valid  Postcode");

            RuleFor(x => x.Suburb).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter the suburb");

            RuleFor(x => x.DaysRequired).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select days");

            RuleFor(x => x.FoodAllergies).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select yes/no");

            RuleFor(x => x.Specify).Cascade(CascadeMode.Stop).NotEmpty().When(x => x.FoodAllergies == "Yes").WithMessage("Please specify the allergies detail");

            RuleFor(x => x.HotMealTypeStandard).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select hot meal type");

            RuleFor(x => x.HotMealTypeVegetarian).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select hot meal type");

            RuleFor(x => x.DessertType).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select dessert type");

            RuleFor(x => x.MealPreparation).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select meal preparation");

            RuleFor(x => x.ClientPreference).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select client preference");


            RuleFor(x => x.DeliveryInstructions).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please enter delivery instructions");

            RuleFor(x => x.AccountEmail).Cascade(CascadeMode.Stop).MaximumLength(128).WithMessage("Email cannot be more than 128 characters.")
            .Must((model, value) =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return true; // Skip validation when empty

                try
                {
                    return Regex.IsMatch(
                        value,
                        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
                        RegexOptions.None,
                        TimeSpan.FromMilliseconds(200) // timeout
                    );
                }
                catch (RegexMatchTimeoutException)
                {
                    return false;
                }
            }).When(x => !string.IsNullOrWhiteSpace(x.AccountEmail)).WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNumber).Cascade(CascadeMode.Stop)
            .Must((model, value) =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return true; // skip validation

                try
                {
                    return Regex.IsMatch(
                        value,
                        @"^\d{6,12}$",
                        RegexOptions.None,
                        TimeSpan.FromMilliseconds(200)  // timeout here
                    );
                }
                catch (RegexMatchTimeoutException)
                {
                    return false;
                }
            }).When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber)).WithMessage("Please enter a valid phone number.");

            RuleFor(x => x.AccountContact).Cascade(CascadeMode.Stop)
            .Must((model, value) =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return true; // skip validation

                try
                {
                    return Regex.IsMatch(
                        value,
                        @"^\d{6,12}$",
                        RegexOptions.None,
                        TimeSpan.FromMilliseconds(200)  // timeout here
                    );
                }
                catch (RegexMatchTimeoutException)
                {
                    return false;
                }
            })
            .When(x => !string.IsNullOrWhiteSpace(x.AccountContact)).WithMessage("Please enter a valid account contact");

            RuleFor(x => x.NhiNo).Cascade(CascadeMode.Stop)
               .Must((model, value) =>
               {
                   if (string.IsNullOrWhiteSpace(value))
                       return true; // allow empty, or validate NotEmpty() separately

                   try
                   {
                       return Regex.IsMatch(
                           value,
                           @"^[A-Za-z]{3}[0-9]{4}$",
                           RegexOptions.None,
                           TimeSpan.FromMilliseconds(200) // timeout
                       );
                   }
                   catch (RegexMatchTimeoutException)
                   {
                       return false;
                   }
               })
                .WithMessage("Please enter a valid Nhi number.");

            RuleFor(x => x.ReferrerId).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a referrer ID");

            RuleFor(x => x.ReferralDate).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select referral date");

            RuleFor(x => x.AltRegion).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a region");

            RuleFor(x => x.Kitchen).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a kitchen");

            RuleFor(x => x.AltRoute).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select a route");

            RuleFor(x => x.ReferredByAcc).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Please select yes/no");
            RuleFor(x => x.AltClaimNumber).Cascade(CascadeMode.Stop).NotEmpty().When(x => x.ReferredByAcc == "Yes").WithMessage("Please enter claim number");
            RuleFor(x => x.AltStartDate).Cascade(CascadeMode.Stop).NotEmpty().When(x => x.ReferredByAcc == "Yes").WithMessage("Please select start date");
            RuleFor(x => x.AltEndDate).Cascade(CascadeMode.Stop).NotEmpty().When(x => x.ReferredByAcc == "Yes").WithMessage("Please select end date");
            RuleFor(x => x.AltPONumber).Cascade(CascadeMode.Stop).NotEmpty().When(x => x.ReferredByAcc == "Yes").WithMessage("Please select po number");


        }
    }
}
