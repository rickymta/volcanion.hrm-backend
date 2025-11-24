using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;

public record CreatePerformanceReviewCommand(
    Guid EmployeeId,
    Guid ReviewerId,
    ReviewPeriod Period,
    int Year,
    int? Quarter = null,
    int? Month = null
) : IRequest<Result<PerformanceReviewResponse>>;

public record PerformanceReviewResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    Guid ReviewerId,
    string Period,
    int Year,
    int? Quarter,
    int? Month,
    DateTime ReviewDate,
    string Status,
    decimal? OverallScore
);
