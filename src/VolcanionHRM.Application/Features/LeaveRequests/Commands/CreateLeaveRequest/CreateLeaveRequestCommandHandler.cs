using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, Result<LeaveRequestResponse>>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveRequestCommandHandler(
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LeaveRequestResponse>> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<LeaveRequestResponse>.Failure("Employee not found");
        }

        if (!Enum.TryParse<LeaveType>(request.LeaveType, true, out var leaveType))
        {
            return Result<LeaveRequestResponse>.Failure("Invalid leave type");
        }

        var leaveRequest = new LeaveRequest(
            request.EmployeeId,
            request.FromDate,
            request.ToDate,
            leaveType,
            request.Reason
        );

        await _leaveRequestRepository.AddAsync(leaveRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new LeaveRequestResponse(
            leaveRequest.Id,
            leaveRequest.EmployeeId,
            leaveRequest.FromDate,
            leaveRequest.ToDate,
            leaveRequest.LeaveType.ToString(),
            leaveRequest.Status.ToString(),
            leaveRequest.TotalDays
        );

        return Result<LeaveRequestResponse>.Success(response);
    }
}
