using FluentValidation;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.SubmitReview;

public class SubmitReviewCommandValidator : AbstractValidator<SubmitReviewCommand>
{
    public SubmitReviewCommandValidator()
    {
        RuleFor(x => x.ProductivityScore)
            .InclusiveBetween(1, 5).WithMessage("Productivity score must be between 1 and 5");

        RuleFor(x => x.QualityScore)
            .InclusiveBetween(1, 5).WithMessage("Quality score must be between 1 and 5");

        RuleFor(x => x.TeamworkScore)
            .InclusiveBetween(1, 5).WithMessage("Teamwork score must be between 1 and 5");

        RuleFor(x => x.LeadershipScore)
            .InclusiveBetween(1, 5).WithMessage("Leadership score must be between 1 and 5");

        RuleFor(x => x.InitiativeScore)
            .InclusiveBetween(1, 5).WithMessage("Initiative score must be between 1 and 5");
    }
}
