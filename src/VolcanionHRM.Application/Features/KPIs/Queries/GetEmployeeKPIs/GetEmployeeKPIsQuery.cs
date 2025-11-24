using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.KPIs.Commands.CreateKPI;

namespace VolcanionHRM.Application.Features.KPIs.Queries.GetEmployeeKPIs;

public record GetEmployeeKPIsQuery(Guid EmployeeId) : IRequest<Result<List<KPIResponse>>>;

public class GetEmployeeKPIsQueryHandler : IRequestHandler<GetEmployeeKPIsQuery, Result<List<KPIResponse>>>
{
    private readonly IKPIRepository _kpiRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeKPIsQueryHandler(
        IKPIRepository kpiRepository,
        IEmployeeRepository employeeRepository)
    {
        _kpiRepository = kpiRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<List<KPIResponse>>> Handle(GetEmployeeKPIsQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<KPIResponse>>.Failure("Employee not found");
        }

        var kpis = await _kpiRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);

        var response = kpis.Select(k => new KPIResponse(
            k.Id,
            k.EmployeeId,
            k.Employee?.User.FullName,
            k.Name,
            k.Category.ToString(),
            k.TargetValue,
            k.ActualValue,
            k.Unit.ToString(),
            k.AchievementPercentage,
            k.Status.ToString()
        )).ToList();

        return Result<List<KPIResponse>>.Success(response);
    }
}
