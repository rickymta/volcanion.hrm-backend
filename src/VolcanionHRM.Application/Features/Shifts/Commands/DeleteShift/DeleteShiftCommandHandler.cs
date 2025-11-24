using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Shifts.Commands.DeleteShift;

public class DeleteShiftCommandHandler : IRequestHandler<DeleteShiftCommand, Result<bool>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public DeleteShiftCommandHandler(
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<bool>> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetByIdAsync(request.Id, cancellationToken);
        if (shift == null)
        {
            return Result<bool>.Failure("Shift not found");
        }

        // Soft delete by deactivating
        shift.Deactivate();
        _shiftRepository.Update(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveByPrefixAsync("shifts:", cancellationToken);

        return Result<bool>.Success(true);
    }
}
