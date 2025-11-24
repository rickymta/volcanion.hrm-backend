using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Queries.GetEmployeeReviews;

public record GetEmployeeReviewsQuery(Guid EmployeeId) : IRequest<Result<List<PerformanceReviewResponse>>>;
