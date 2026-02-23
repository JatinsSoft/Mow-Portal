using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MealsOnWheels.SPA.Validators.Master.MealPrice
{
    public class MealPriceValidator : AbstractValidator<MealPriceRequestDto>
    {

        public MealPriceValidator()
        {
            RuleFor(x => x.UnitSellingPrice)
                    .Cascade(CascadeMode.Stop)
                   .NotNull().WithMessage("Please enter meal price. 0 or near around 0 will not be considered as a price, the price should be greater than 1 NZD")
                    .GreaterThan(1).WithMessage("Please enter meal price. 0 or near around 0 will not be considered as a price, the price should be greater than 1 NZD");
        }

        private static bool BeValidDecimalFormat(decimal? value)
        {
            if (value == null)
                return true;
            // Avoid ToString("G29") for culture-sensitive formats
            var str = value.Value.ToString("0.################################################################", CultureInfo.InvariantCulture);
            return Regex.IsMatch(str, @"^\d{1,12}(\.\d{1,8})?$");
        }
    }
}
