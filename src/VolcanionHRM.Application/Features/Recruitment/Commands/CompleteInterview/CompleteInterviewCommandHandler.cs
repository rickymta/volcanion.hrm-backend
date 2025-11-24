using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.CompleteInterview;

public class CompleteInterviewCommandHandler : IRequestHandler<CompleteInterviewCommand, Result<bool>>
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteInterviewCommandHandler(
        IInterviewRepository interviewRepository,
        IUnitOfWork unitOfWork)
    {
        _interviewRepository = interviewRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(CompleteInterviewCommand request, CancellationToken cancellationToken)
    {
        var interview = await _interviewRepository.GetByIdAsync(request.Id, cancellationToken);
        if (interview == null)
        {
            return Result<bool>.Failure("Interview not found");
        }

        interview.Complete(
            request.TechnicalScore ?? 0,
            request.CommunicationScore ?? 0,
            request.CulturalFitScore ?? 0,
            request.Feedback ?? string.Empty,
            request.Result
        );

        _interviewRepository.Update(interview);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
