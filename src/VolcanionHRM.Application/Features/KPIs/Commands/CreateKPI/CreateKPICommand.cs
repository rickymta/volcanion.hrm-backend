using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.KPIs.Commands.CreateKPI;

public record CreateKPICommand(
    Guid EmployeeId,
    Guid? PerformanceReviewId,
    string Name,
    KPICategory Category,
    MeasurementUnit Unit,
    string Description,
    decimal TargetValue,
    decimal Weight,
    DateTime StartDate,
    DateTime EndDate,
    Guid CreatedBy
) : IRequest<Result<KPIResponse>>;

public record KPIResponse(
    Guid Id,
    Guid? EmployeeId,
    string? EmployeeName,
    string Name,
    string Category,
    decimal TargetValue,
    decimal? ActualValue,
    string Unit,
    decimal? AchievementPercentage,
    string Status
);
