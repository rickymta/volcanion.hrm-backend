using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Attendance.Commands.CheckIn;

public class CheckInCommandHandler : IRequestHandler<CheckInCommand, Result<CheckInResponse>>
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CheckInCommandHandler(
        IAttendanceRepository attendanceRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _attendanceRepository = attendanceRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CheckInResponse>> Handle(CheckInCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<CheckInResponse>.Failure("Employee not found");
        }

        // Check if already checked in today
        var todayAttendance = await _attendanceRepository.GetTodayAttendanceAsync(request.EmployeeId, cancellationToken);
        if (todayAttendance != null && !todayAttendance.CheckOutAt.HasValue)
        {
            return Result<CheckInResponse>.Failure("Already checked in today");
        }

        if (!Enum.TryParse<AttendanceType>(request.AttendanceType, true, out var attendanceType))
        {
            return Result<CheckInResponse>.Failure("Invalid attendance type");
        }

        if (!Enum.TryParse<AttendanceSource>(request.Source, true, out var source))
        {
            return Result<CheckInResponse>.Failure("Invalid source");
        }

        var attendance = new Domain.Entities.Attendance(
            request.EmployeeId,
            DateTime.UtcNow,
            attendanceType,
            source,
            request.Notes
        );

        await _attendanceRepository.AddAsync(attendance, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CheckInResponse(
            attendance.Id,
            attendance.EmployeeId,
            attendance.CheckInAt
        );

        return Result<CheckInResponse>.Success(response);
    }
}
