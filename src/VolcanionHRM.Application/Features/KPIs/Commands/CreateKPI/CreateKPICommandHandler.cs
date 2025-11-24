using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.KPIs.Commands.CreateKPI;

public class CreateKPICommandHandler : IRequestHandler<CreateKPICommand, Result<KPIResponse>>
{
    private readonly IKPIRepository _kpiRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateKPICommandHandler(
        IKPIRepository kpiRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _kpiRepository = kpiRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<KPIResponse>> Handle(CreateKPICommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<KPIResponse>.Failure("Employee not found");
        }

        var kpi = new KPI(
            request.Name,
            request.Description,
            request.Category,
            request.Unit,
            request.TargetValue,
            request.Weight,
            request.StartDate,
            request.EndDate,
            request.CreatedBy
        );

        kpi.AssignToEmployee(request.EmployeeId);

        await _kpiRepository.AddAsync(kpi, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new KPIResponse(
            kpi.Id,
            kpi.EmployeeId,
            employee.User.FullName,
            kpi.Name,
            kpi.Category.ToString(),
            kpi.TargetValue,
            kpi.ActualValue,
            kpi.Unit.ToString(),
            kpi.AchievementPercentage,
            kpi.Status.ToString()
        );

        return Result<KPIResponse>.Success(response);
    }
}
