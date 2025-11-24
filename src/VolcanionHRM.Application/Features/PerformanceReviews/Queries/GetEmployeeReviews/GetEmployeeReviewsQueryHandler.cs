using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Queries.GetEmployeeReviews;

public class GetEmployeeReviewsQueryHandler : IRequestHandler<GetEmployeeReviewsQuery, Result<List<PerformanceReviewResponse>>>
{
    private readonly IPerformanceReviewRepository _reviewRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeReviewsQueryHandler(
        IPerformanceReviewRepository reviewRepository,
        IEmployeeRepository employeeRepository)
    {
        _reviewRepository = reviewRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<List<PerformanceReviewResponse>>> Handle(GetEmployeeReviewsQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<PerformanceReviewResponse>>.Failure("Employee not found");
        }

        var reviews = await _reviewRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);

        var response = reviews.Select(r => new PerformanceReviewResponse(
            r.Id,
            r.EmployeeId,
            r.Employee.User.FullName,
            r.ReviewerId,
            r.Period.ToString(),
            r.Year,
            r.Quarter,
            r.Month,
            r.ReviewDate,
            r.Status.ToString(),
            r.OverallScore
        )).ToList();

        return Result<List<PerformanceReviewResponse>>.Success(response);
    }
}
