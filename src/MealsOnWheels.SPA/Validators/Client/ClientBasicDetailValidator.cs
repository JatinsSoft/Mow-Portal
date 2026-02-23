using MealsOnWheels.SPA.Components.Models.Client;
using FluentValidation;
namespace MealsOnWheels.SPA.Validators.Client
{
    public class ClientBasicDetailValidator : AbstractValidator<ClientDetailRequestDto>
    {
        public ClientBasicDetailValidator() {
       
          
            RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("First name is required")
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(128).WithMessage("first Name cannot be more than 128 characters.");
            RuleFor(x => x.LastName).Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Last name is required")
               .NotEmpty().WithMessage("Last name is required")
               .MaximumLength(128).WithMessage("last Name cannot be more than 128 characters.");
            RuleFor(x => x.Address1).Cascade(CascadeMode.Stop)
              .NotNull().WithMessage("Address line 1 is required")
              .NotEmpty().WithMessage("Address line 1 is required")
              .MaximumLength(256).WithMessage("Address Line 1 cannot exceed 256 characters.");
            RuleFor(x => x.Suburb).Cascade(CascadeMode.Stop)
             .NotNull().WithMessage("Suburb is required")
             .NotEmpty().WithMessage("Suburb is required")
             .MaximumLength(128).WithMessage("suburb cannot be more than 128 characters.");
            RuleFor(x => x.DeliveryInstruction).Cascade(CascadeMode.Stop)
           .NotNull().WithMessage("Delivery instruction is required")
           .NotEmpty().WithMessage("Delivery instruction is required")
           .MaximumLength(256).WithMessage("delivery instruction cannot be more than 256 characters.");
           RuleFor(x => x.OracleId)
                .MaximumLength(128).WithMessage("Oracale Id cannot be more than 128 characters.");

            RuleFor(x => x.MowDhbId)
                 .NotNull()
                .WithMessage("District is required");
            RuleFor(x => x.MowCityId)
               .NotNull()
              .WithMessage("City is required");

            RuleFor(x => x.MowKitchenId)
               .NotNull()
               .WithMessage("Kitchen is required");

            RuleFor(x => x.Title)
     .NotEmpty()
     .WithMessage("Title is required");

            RuleFor(x => x.MowRoutesId)
               .NotNull()
               .WithMessage("Route is required");

            RuleFor(x => x.SequenceNoText)
                    .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Sequence number is required")
            .Matches(@"^\d{1,128}$").WithMessage("sequence number must be numeric and up to 128 digits.");


            RuleFor(x => x.EmailId)
        .Cascade(CascadeMode.Stop)
        .MaximumLength(128).WithMessage("Email cannot be more than 128 characters.")
        .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").When(x => !string.IsNullOrWhiteSpace(x.EmailId)).WithMessage("Invalid email format.");

          

            RuleFor(x => x.PhoneNumber)
.Cascade(CascadeMode.Stop)
.Matches(@"^\d{6,12}$").When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber)).WithMessage("Phone number must be between 6 and 12 digits.");



            RuleFor(x => x.Zipcode)
    .Cascade(CascadeMode.Stop)
    .NotEmpty().WithMessage("Zipcode should contain 4-8 digits")
    .Matches(@"^\d{4,8}$").WithMessage("Zipcode should contain 4-8 digits");

           
            RuleFor(x => x.ACCQuotenumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Please enter ACC Quote number")
                .When(x => x.Accident == true);
            
            RuleFor(x => x.ACCDate)
                .NotNull().WithMessage("ACC From Date is required")
                .When(x => x.Accident == true);

            RuleFor(x => x.ACCToDate)
               .NotNull().WithMessage("ACC To Date is required")
               .When(x => x.Accident == true);

            RuleFor(x => x.SapId)
                .MaximumLength(128).WithMessage("SAP Id cannot be more than 128 characters.");

        }
    }
}
