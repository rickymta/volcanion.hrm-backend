using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result<EmployeeResponse>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public CreateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository,
        IUserRepository userRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _employeeRepository = employeeRepository;
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<EmployeeResponse>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Check if employee code already exists
        var existingEmployee = await _employeeRepository.GetByCodeAsync(request.EmployeeCode, cancellationToken);
        if (existingEmployee != null)
        {
            return Result<EmployeeResponse>.Failure("Employee code already exists");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return Result<EmployeeResponse>.Failure("User not found");
        }

        // Check if user already has an employee record
        var userEmployee = await _employeeRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        if (userEmployee != null)
        {
            return Result<EmployeeResponse>.Failure("User already has an employee record");
        }

        // Check if department exists (if provided)
        Department? department = null;
        if (request.DepartmentId.HasValue)
        {
            department = await _departmentRepository.GetByIdAsync(request.DepartmentId.Value, cancellationToken);
            if (department == null)
            {
                return Result<EmployeeResponse>.Failure("Department not found");
            }
        }

        // Create employee
        var employee = new Employee(
            request.EmployeeCode,
            request.UserId,
            request.DepartmentId,
            request.Position,
            request.DateOfJoining
        );

        employee.Update(
            request.DepartmentId,
            request.Position,
            request.Address,
            request.Phone,
            request.DateOfBirth
        );

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate employee cache
        await _cacheService.RemoveByPrefixAsync("employees:", cancellationToken);

        var response = new EmployeeResponse(
            employee.Id,
            employee.EmployeeCode,
            employee.UserId,
            user.FullName,
            employee.DepartmentId,
            department?.Name,
            employee.Position,
            employee.DateOfJoining,
            employee.Status.ToString()
        );

        return Result<EmployeeResponse>.Success(response);
    }
}
