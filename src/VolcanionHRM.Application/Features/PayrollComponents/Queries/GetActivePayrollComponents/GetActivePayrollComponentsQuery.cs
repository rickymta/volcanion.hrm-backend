using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.PayrollComponents.Commands.CreatePayrollComponent;

namespace VolcanionHRM.Application.Features.PayrollComponents.Queries.GetActivePayrollComponents;

public record GetActivePayrollComponentsQuery : IRequest<Result<List<PayrollComponentResponse>>>;

public class GetActivePayrollComponentsQueryHandler : IRequestHandler<GetActivePayrollComponentsQuery, Result<List<PayrollComponentResponse>>>
{
    private readonly IPayrollComponentRepository _componentRepository;

    public GetActivePayrollComponentsQueryHandler(IPayrollComponentRepository componentRepository)
    {
        _componentRepository = componentRepository;
    }

    public async Task<Result<List<PayrollComponentResponse>>> Handle(GetActivePayrollComponentsQuery request, CancellationToken cancellationToken)
    {
        var components = await _componentRepository.GetActiveComponentsAsync(cancellationToken);

        var response = components.Select(c => new PayrollComponentResponse(
            c.Id,
            c.Code,
            c.Name,
            c.Type.ToString(),
            c.CalculationType.ToString(),
            c.Value,
            c.IsTaxable,
            c.IsStatutory,
            c.IsActive
        )).ToList();

        return Result<List<PayrollComponentResponse>>.Success(response);
    }
}
