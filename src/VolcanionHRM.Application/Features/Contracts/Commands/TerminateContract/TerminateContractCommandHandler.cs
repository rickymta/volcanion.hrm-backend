using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Contracts.Commands.TerminateContract;

public class TerminateContractCommandHandler : IRequestHandler<TerminateContractCommand, Result<bool>>
{
    private readonly IContractRepository _contractRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TerminateContractCommandHandler(
        IContractRepository contractRepository,
        IUnitOfWork unitOfWork)
    {
        _contractRepository = contractRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(TerminateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetByIdAsync(request.Id, cancellationToken);
        if (contract == null)
        {
            return Result<bool>.Failure("Contract not found");
        }

        contract.Terminate(request.TerminationDate);
        _contractRepository.Update(contract);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
