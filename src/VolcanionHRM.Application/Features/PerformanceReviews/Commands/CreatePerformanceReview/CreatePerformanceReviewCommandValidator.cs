using FluentValidation;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;

public class CreatePerformanceReviewCommandValidator : AbstractValidator<CreatePerformanceReviewCommand>
{
    public CreatePerformanceReviewCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required");

        RuleFor(x => x.ReviewerId)
            .NotEmpty().WithMessage("Reviewer ID is required");

        RuleFor(x => x.Year)
            .GreaterThan(2000).WithMessage("Year must be valid")
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1).WithMessage("Year cannot be too far in the future");

        RuleFor(x => x.Quarter)
            .InclusiveBetween(1, 4)
            .When(x => x.Quarter.HasValue && x.Period == ReviewPeriod.Quarterly)
            .WithMessage("Quarter must be between 1 and 4");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12)
            .When(x => x.Month.HasValue && x.Period == ReviewPeriod.Monthly)
            .WithMessage("Month must be between 1 and 12");
    }
}
