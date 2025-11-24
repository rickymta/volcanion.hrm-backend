using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.PerformanceReviews.Commands.SubmitReview;

public class SubmitReviewCommandHandler : IRequestHandler<SubmitReviewCommand, Result<bool>>
{
    private readonly IPerformanceReviewRepository _reviewRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitReviewCommandHandler(
        IPerformanceReviewRepository reviewRepository,
        IUnitOfWork unitOfWork)
    {
        _reviewRepository = reviewRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _reviewRepository.GetByIdAsync(request.Id, cancellationToken);
        if (review == null)
        {
            return Result<bool>.Failure("Performance review not found");
        }

        review.SetScores(
            request.ProductivityScore,
            request.QualityScore,
            request.TeamworkScore,
            request.LeadershipScore,
            request.InitiativeScore
        );

        review.Submit();
        _reviewRepository.Update(review);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
