using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.SubmitReview;

public record SubmitReviewCommand(
    Guid Id,
    int ProductivityScore,
    int QualityScore,
    int TeamworkScore,
    int LeadershipScore,
    int InitiativeScore,
    string? Strengths,
    string? Weaknesses,
    string? Goals,
    string? Comments
) : IRequest<Result<bool>>;
