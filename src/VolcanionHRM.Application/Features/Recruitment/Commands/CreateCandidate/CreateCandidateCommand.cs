using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.CreateCandidate;

public record CreateCandidateCommand(
    string FullName,
    string Email,
    string? PhoneNumber,
    string? Address,
    DateTime? DateOfBirth,
    Guid? JobPositionId,
    string? AppliedPosition,
    CandidateSource Source,
    string? ResumePath,
    string? CoverLetter,
    decimal? ExpectedSalary,
    int? YearsOfExperience,
    string? Skills,
    string? Education,
    Guid? AssignedRecruiter
) : IRequest<Result<CandidateResponse>>;

public record CandidateResponse(
    Guid Id,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? AppliedPosition,
    string Source,
    string Status,
    int CurrentStage,
    DateTime? ApplicationDate,
    Guid? AssignedRecruiter,
    int? OverallRating
);
