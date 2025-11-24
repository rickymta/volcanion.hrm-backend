using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Contracts.Commands.CreateContract;

namespace VolcanionHRM.Application.Features.Contracts.Queries.GetEmployeeContracts;

public class GetEmployeeContractsQueryHandler : IRequestHandler<GetEmployeeContractsQuery, Result<List<ContractResponse>>>
{
    private readonly IContractRepository _contractRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeContractsQueryHandler(
        IContractRepository contractRepository,
        IEmployeeRepository employeeRepository)
    {
        _contractRepository = contractRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<List<ContractResponse>>> Handle(GetEmployeeContractsQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<ContractResponse>>.Failure("Employee not found");
        }

        var contracts = await _contractRepository.GetActiveContractsByEmployeeIdAsync(request.EmployeeId, cancellationToken);

        var response = contracts.Select(c => new ContractResponse(
            c.Id,
            c.EmployeeId,
            c.Employee.User.FullName,
            c.ContractNumber,
            c.Type.ToString(),
            c.StartDate,
            c.EndDate,
            c.BaseSalary,
            c.Status.ToString(),
            c.SignedDate
        )).ToList();

        return Result<List<ContractResponse>>.Success(response);
    }
}
