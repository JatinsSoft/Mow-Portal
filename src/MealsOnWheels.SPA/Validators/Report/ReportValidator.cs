using FluentValidation;
using MealsOnWheels.SPA.Components.Models.Reports;

namespace MealsOnWheels.SPA.Validators.Report
{
    public class ReportValidator : AbstractValidator<ReportDto>
    {
        public ReportValidator()
        {
            RuleFor(x => x.FromDate).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("From date is mandatory.")
                .NotEmpty().WithMessage("From date is mandatory.")
                .LessThanOrEqualTo(x => x.ToDate)
                .When(x => x.ToDate.HasValue).WithMessage("From date should be earlier than or equals To Date");

            RuleFor(x => x.ToDate).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("To date is mandatory.")
                .NotEmpty().WithMessage("To date is mandatory.")
                .GreaterThanOrEqualTo(x => x.FromDate).WithMessage("To date cannot be earlier than From date");
        }
    }
}