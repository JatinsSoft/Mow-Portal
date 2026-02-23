using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Client;

namespace MealsOnWheels.SPA.Validators.Client
{
    public class AdditionalInfoValidator : AbstractValidator<AdditionalInfoRequestDto>
    {
        public AdditionalInfoValidator()
        {
            RuleFor(x => x.MowRefferalId).Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Please select Refferal")
               .NotEmpty().WithMessage("Refferal is mandatory")
               .WithMessage("Refferal is mandatory");
            RuleFor(x => x.MowEthnicityId).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Please select Ethnicity")
            .NotEmpty().WithMessage("Ethnicity is mandatory")
            .WithMessage("Ethnicity is mandatory");
            RuleFor(x => x.ReferralDate).Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Please select Referral Date")
               .Must(date => date == null || date <= DateTime.Today).WithMessage("Referral Date cannot be in the future");
        }
    }
}