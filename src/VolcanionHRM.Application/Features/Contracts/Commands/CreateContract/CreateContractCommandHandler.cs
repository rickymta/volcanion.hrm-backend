using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Contracts.Commands.CreateContract;

public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, Result<ContractResponse>>
{
    private readonly IContractRepository _contractRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateContractCommandHandler(
        IContractRepository contractRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _contractRepository = contractRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ContractResponse>> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<ContractResponse>.Failure("Employee not found");
        }

        if (await _contractRepository.ContractNumberExistsAsync(request.ContractNumber, cancellationToken))
        {
            return Result<ContractResponse>.Failure("Contract number already exists");
        }

        var contract = new Contract(
            request.EmployeeId,
            request.ContractNumber,
            request.Type,
            request.StartDate,
            request.BaseSalary
        );

        await _contractRepository.AddAsync(contract, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new ContractResponse(
            contract.Id,
            contract.EmployeeId,
            employee.User.FullName,
            contract.ContractNumber,
            contract.Type.ToString(),
            contract.StartDate,
            contract.EndDate,
            contract.BaseSalary,
            contract.Status.ToString(),
            contract.SignedDate
        );

        return Result<ContractResponse>.Success(response);
    }
}
