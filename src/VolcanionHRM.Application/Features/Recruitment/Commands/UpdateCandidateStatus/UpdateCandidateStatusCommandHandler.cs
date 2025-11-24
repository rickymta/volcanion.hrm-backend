using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.UpdateCandidateStatus;

public class UpdateCandidateStatusCommandHandler : IRequestHandler<UpdateCandidateStatusCommand, Result<bool>>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCandidateStatusCommandHandler(
        ICandidateRepository candidateRepository,
        IUnitOfWork unitOfWork)
    {
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(UpdateCandidateStatusCommand request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.Id, cancellationToken);
        if (candidate == null)
        {
            return Result<bool>.Failure("Candidate not found");
        }

        if (request.CurrentStage.HasValue)
        {
            candidate.MoveToStage(request.CurrentStage.Value);
        }        _candidateRepository.Update(candidate);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
