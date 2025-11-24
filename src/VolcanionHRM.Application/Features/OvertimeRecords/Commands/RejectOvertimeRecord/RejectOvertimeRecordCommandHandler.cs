using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.RejectOvertimeRecord;

public class RejectOvertimeRecordCommandHandler : IRequestHandler<RejectOvertimeRecordCommand, Result<bool>>
{
    private readonly IOvertimeRecordRepository _overtimeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectOvertimeRecordCommandHandler(
        IOvertimeRecordRepository overtimeRepository,
        IUnitOfWork unitOfWork)
    {
        _overtimeRepository = overtimeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(RejectOvertimeRecordCommand request, CancellationToken cancellationToken)
    {
        var overtime = await _overtimeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (overtime == null)
        {
            return Result<bool>.Failure("Overtime record not found");
        }

        overtime.Reject(request.ApprovedBy, request.RejectionReason);
        _overtimeRepository.Update(overtime);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
