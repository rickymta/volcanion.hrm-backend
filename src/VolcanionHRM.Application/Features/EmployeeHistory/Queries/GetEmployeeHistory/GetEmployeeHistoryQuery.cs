using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.EmployeeHistory.Commands.CreateEmployeeHistory;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.EmployeeHistory.Queries.GetEmployeeHistory;

public record GetEmployeeHistoryQuery(
    Guid EmployeeId,
    HistoryType? Type = null
) : IRequest<Result<List<EmployeeHistoryResponse>>>;

public class GetEmployeeHistoryQueryHandler : IRequestHandler<GetEmployeeHistoryQuery, Result<List<EmployeeHistoryResponse>>>
{
    private readonly IEmployeeHistoryRepository _historyRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeHistoryQueryHandler(
        IEmployeeHistoryRepository historyRepository,
        IEmployeeRepository employeeRepository)
    {
        _historyRepository = historyRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<List<EmployeeHistoryResponse>>> Handle(GetEmployeeHistoryQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<EmployeeHistoryResponse>>.Failure("Employee not found");
        }

        var histories = await _historyRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);

        if (request.Type.HasValue)
        {
            histories = histories.Where(h => h.Type == request.Type.Value).ToList();
        }

        var response = histories.Select(h => new EmployeeHistoryResponse(
            h.Id,
            h.EmployeeId,
            h.Employee.User.FullName,
            h.Type.ToString(),
            h.EffectiveDate,
            h.Description,
            h.CreatedAt
        )).ToList();

        return Result<List<EmployeeHistoryResponse>>.Success(response);
    }
}
