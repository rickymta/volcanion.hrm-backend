using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.PayrollComponents.Commands.CreatePayrollComponent;

public class CreatePayrollComponentCommandHandler : IRequestHandler<CreatePayrollComponentCommand, Result<PayrollComponentResponse>>
{
    private readonly IPayrollComponentRepository _componentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePayrollComponentCommandHandler(
        IPayrollComponentRepository componentRepository,
        IUnitOfWork unitOfWork)
    {
        _componentRepository = componentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PayrollComponentResponse>> Handle(CreatePayrollComponentCommand request, CancellationToken cancellationToken)
    {
        var existingCode = await _componentRepository.GetByCodeAsync(request.Code, cancellationToken);
        if (existingCode != null)
        {
            return Result<PayrollComponentResponse>.Failure("A component with this code already exists");
        }

        var component = new PayrollComponent(
            request.Name,
            request.Code,
            request.Type,
            request.CalculationType,
            request.Value
        );

        component.SetTaxable(request.IsTaxable);
        component.SetStatutory(request.IsStatutory);

        await _componentRepository.AddAsync(component, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new PayrollComponentResponse(
            component.Id,
            component.Code,
            component.Name,
            component.Type.ToString(),
            component.CalculationType.ToString(),
            component.Value,
            component.IsTaxable,
            component.IsStatutory,
            component.IsActive
        );

        return Result<PayrollComponentResponse>.Success(response);
    }
}
