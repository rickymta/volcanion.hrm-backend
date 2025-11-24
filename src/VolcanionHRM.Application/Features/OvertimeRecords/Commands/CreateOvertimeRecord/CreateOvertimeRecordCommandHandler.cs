using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.CreateOvertimeRecord;

public class CreateOvertimeRecordCommandHandler : IRequestHandler<CreateOvertimeRecordCommand, Result<OvertimeRecordResponse>>
{
    private readonly IOvertimeRecordRepository _overtimeRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOvertimeRecordCommandHandler(
        IOvertimeRecordRepository overtimeRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _overtimeRepository = overtimeRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<OvertimeRecordResponse>> Handle(CreateOvertimeRecordCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<OvertimeRecordResponse>.Failure("Employee not found");
        }

        var overtime = new OvertimeRecord(
            request.EmployeeId,
            request.Date,
            request.StartTime,
            request.EndTime,
            request.Type
        );

        await _overtimeRepository.AddAsync(overtime, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new OvertimeRecordResponse(
            overtime.Id,
            overtime.EmployeeId,
            employee.User.FullName,
            overtime.Date,
            overtime.StartTime,
            overtime.EndTime,
            overtime.Type.ToString(),
            overtime.Hours,
            overtime.Multiplier,
            request.Reason,
            overtime.Status.ToString(),
            overtime.ApprovedBy,
            overtime.ApprovedAt,
            overtime.RejectionReason
        );

        return Result<OvertimeRecordResponse>.Success(response);
    }
}
