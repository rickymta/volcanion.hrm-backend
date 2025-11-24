using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Contracts.Commands.CreateContract;

namespace VolcanionHRM.Application.Features.Contracts.Queries.GetEmployeeContracts;

public record GetEmployeeContractsQuery(Guid EmployeeId) : IRequest<Result<List<ContractResponse>>>;
