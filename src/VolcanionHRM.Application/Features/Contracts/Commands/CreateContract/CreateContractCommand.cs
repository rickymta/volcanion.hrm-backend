using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Contracts.Commands.CreateContract;

public record CreateContractCommand(
    Guid EmployeeId,
    string ContractNumber,
    ContractType Type,
    DateTime StartDate,
    DateTime? EndDate,
    decimal BaseSalary,
    string? Terms,
    string? FilePath
) : IRequest<Result<ContractResponse>>;

public record ContractResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    string ContractNumber,
    string Type,
    DateTime StartDate,
    DateTime? EndDate,
    decimal BaseSalary,
    string Status,
    DateTime? SignedDate
);
