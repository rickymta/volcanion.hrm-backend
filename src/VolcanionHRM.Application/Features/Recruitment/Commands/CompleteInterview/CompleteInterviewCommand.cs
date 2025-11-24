using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.CompleteInterview;

public record CompleteInterviewCommand(
    Guid Id,
    string? Feedback,
    int? TechnicalScore,
    int? CommunicationScore,
    int? CulturalFitScore,
    int? OverallScore,
    InterviewResult Result
) : IRequest<Result<bool>>;
