using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.KPIs.Commands.UpdateKPIProgress;

public class UpdateKPIProgressCommandHandler : IRequestHandler<UpdateKPIProgressCommand, Result<bool>>
{
    private readonly IKPIRepository _kpiRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateKPIProgressCommandHandler(
        IKPIRepository kpiRepository,
        IUnitOfWork unitOfWork)
    {
        _kpiRepository = kpiRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(UpdateKPIProgressCommand request, CancellationToken cancellationToken)
    {
        var kpi = await _kpiRepository.GetByIdAsync(request.Id, cancellationToken);
        if (kpi == null)
        {
            return Result<bool>.Failure("KPI not found");
        }

        kpi.UpdateProgress(request.ActualValue);
        _kpiRepository.Update(kpi);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
