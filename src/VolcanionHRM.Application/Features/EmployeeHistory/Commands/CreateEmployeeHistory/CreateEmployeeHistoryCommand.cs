using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.EmployeeHistory.Commands.CreateEmployeeHistory;

public record CreateEmployeeHistoryCommand(
    Guid EmployeeId,
    HistoryType Type,
    DateTime EffectiveDate,
    string Description,
    Guid? OldDepartmentId = null,
    Guid? NewDepartmentId = null,
    Guid? OldPositionId = null,
    Guid? NewPositionId = null,
    decimal? OldSalary = null,
    decimal? NewSalary = null,
    string? ChangedBy = null
) : IRequest<Result<EmployeeHistoryResponse>>;

public record EmployeeHistoryResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    string Type,
    DateTime EffectiveDate,
    string Description,
    DateTime RecordedAt
);
