using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.EmployeeHistory.Commands.CreateEmployeeHistory;

public class CreateEmployeeHistoryCommandHandler : IRequestHandler<CreateEmployeeHistoryCommand, Result<EmployeeHistoryResponse>>
{
    private readonly IEmployeeHistoryRepository _historyRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeHistoryCommandHandler(
        IEmployeeHistoryRepository historyRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _historyRepository = historyRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeHistoryResponse>> Handle(CreateEmployeeHistoryCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<EmployeeHistoryResponse>.Failure("Employee not found");
        }

        var history = new Domain.Entities.EmployeeHistory(
            request.EmployeeId,
            request.Type,
            request.EffectiveDate,
            request.Description
        );

        await _historyRepository.AddAsync(history, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new EmployeeHistoryResponse(
            history.Id,
            history.EmployeeId,
            employee.User.FullName,
            history.Type.ToString(),
            history.EffectiveDate,
            history.Description,
            history.CreatedAt
        );

        return Result<EmployeeHistoryResponse>.Success(response);
    }
}
