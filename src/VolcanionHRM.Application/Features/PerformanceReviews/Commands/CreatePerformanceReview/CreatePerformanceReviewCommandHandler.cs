using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;

public class CreatePerformanceReviewCommandHandler : IRequestHandler<CreatePerformanceReviewCommand, Result<PerformanceReviewResponse>>
{
    private readonly IPerformanceReviewRepository _reviewRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePerformanceReviewCommandHandler(
        IPerformanceReviewRepository reviewRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _reviewRepository = reviewRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PerformanceReviewResponse>> Handle(CreatePerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<PerformanceReviewResponse>.Failure("Employee not found");
        }

        var existingReview = await _reviewRepository.GetByEmployeeAndPeriodAsync(
            request.EmployeeId,
            request.Year,
            request.Period,
            cancellationToken);

        if (existingReview != null)
        {
            return Result<PerformanceReviewResponse>.Failure("A review for this period already exists");
        }

        var review = new PerformanceReview(
            request.EmployeeId,
            request.ReviewerId,
            request.Period,
            request.Year
        );

        if (request.Quarter.HasValue)
        {
            review.SetQuarter(request.Quarter.Value);
        }

        if (request.Month.HasValue)
        {
            review.SetMonth(request.Month.Value);
        }

        await _reviewRepository.AddAsync(review, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new PerformanceReviewResponse(
            review.Id,
            review.EmployeeId,
            employee.User.FullName,
            review.ReviewerId,
            review.Period.ToString(),
            review.Year,
            review.Quarter,
            review.Month,
            review.ReviewDate,
            review.Status.ToString(),
            review.OverallScore
        );

        return Result<PerformanceReviewResponse>.Success(response);
    }
}
