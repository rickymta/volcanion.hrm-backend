using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.CreateCandidate;

public class CreateCandidateCommandHandler : IRequestHandler<CreateCandidateCommand, Result<CandidateResponse>>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUnitOfWork unitOfWork)
    {
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CandidateResponse>> Handle(CreateCandidateCommand request, CancellationToken cancellationToken)
    {
        var existingCandidate = await _candidateRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingCandidate != null)
        {
            return Result<CandidateResponse>.Failure("A candidate with this email already exists");
        }

        var candidate = new Candidate(
            request.FullName,
            request.Email,
            request.AppliedPosition ?? "General Application",
            request.Source
        );

        await _candidateRepository.AddAsync(candidate, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CandidateResponse(
            candidate.Id,
            candidate.FullName,
            candidate.Email,
            candidate.PhoneNumber,
            candidate.AppliedPosition,
            candidate.Source.ToString(),
            candidate.Status.ToString(),
            candidate.CurrentStage,
            candidate.ApplicationDate,
            candidate.AssignedRecruiter,
            candidate.OverallRating
        );

        return Result<CandidateResponse>.Success(response);
    }
}
