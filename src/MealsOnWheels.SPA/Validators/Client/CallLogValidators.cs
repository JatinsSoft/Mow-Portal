using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Client;

namespace MealsOnWheels.SPA.Validators.Client
{
   
    public class CallLogValidators : AbstractValidator<CallLogRequestDto>
    {
        public CallLogValidators()
        {
             
           // Validate Details (must not be null or empty, and have a maximum length of 500 characters)
            RuleFor(x => x.Details)
                .NotEmpty()
                .WithMessage("Please enter notes.");
        }
    }
}
