using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

/// <summary>
/// Employee aggregate root
/// </summary>
public class Employee : BaseEntity
{
    public string EmployeeCode { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public string Position { get; private set; } = string.Empty;
    public DateTime DateOfJoining { get; private set; }
    public DateTime? DateOfLeaving { get; private set; }
    public EmployeeStatus Status { get; private set; }
    public string? Address { get; private set; }
    public string? Phone { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    
    // Navigation properties
    public User User { get; private set; } = null!;
    public Department? Department { get; private set; }
    public ICollection<Attendance> Attendances { get; private set; } = new List<Attendance>();
    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();
    public ICollection<Payroll> Payrolls { get; private set; } = new List<Payroll>();

    private Employee() { } // For EF Core

    public Employee(
        string employeeCode, 
        Guid userId, 
        Guid? departmentId, 
        string position, 
        DateTime dateOfJoining)
    {
        Id = Guid.NewGuid();
        EmployeeCode = employeeCode;
        UserId = userId;
        DepartmentId = departmentId;
        Position = position;
        DateOfJoining = dateOfJoining;
        Status = EmployeeStatus.Active;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(Guid? departmentId, string position, string? address, string? phone, DateTime? dateOfBirth)
    {
        DepartmentId = departmentId;
        Position = position;
        Address = address;
        Phone = phone;
        DateOfBirth = dateOfBirth;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Terminate(DateTime dateOfLeaving)
    {
        Status = EmployeeStatus.Terminated;
        DateOfLeaving = dateOfLeaving;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Resign(DateTime dateOfLeaving)
    {
        Status = EmployeeStatus.Resigned;
        DateOfLeaving = dateOfLeaving;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetOnLeave()
    {
        Status = EmployeeStatus.OnLeave;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = EmployeeStatus.Active;
        DateOfLeaving = null;
        UpdatedAt = DateTime.UtcNow;
    }
}
