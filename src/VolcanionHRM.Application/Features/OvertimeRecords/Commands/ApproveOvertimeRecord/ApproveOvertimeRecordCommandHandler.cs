using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.ApproveOvertimeRecord;

public class ApproveOvertimeRecordCommandHandler : IRequestHandler<ApproveOvertimeRecordCommand, Result<bool>>
{
    private readonly IOvertimeRecordRepository _overtimeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveOvertimeRecordCommandHandler(
        IOvertimeRecordRepository overtimeRepository,
        IUnitOfWork unitOfWork)
    {
        _overtimeRepository = overtimeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(ApproveOvertimeRecordCommand request, CancellationToken cancellationToken)
    {
        var overtime = await _overtimeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (overtime == null)
        {
            return Result<bool>.Failure("Overtime record not found");
        }

        overtime.Approve(request.ApprovedBy);
        _overtimeRepository.Update(overtime);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
