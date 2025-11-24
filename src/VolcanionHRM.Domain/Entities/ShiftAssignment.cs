using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class ShiftAssignment : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public Guid ShiftId { get; private set; }
    public Shift Shift { get; private set; } = null!;
    
    public DateTime Date { get; private set; }
    public AssignmentType Type { get; private set; }
    public AssignmentStatus Status { get; private set; }
    public Guid AssignedBy { get; private set; }
    public string? Notes { get; private set; }
    
    // For recurring assignments
    public DateTime? EndDate { get; private set; }
    public RecurrencePattern? Pattern { get; private set; }

    private ShiftAssignment() { } // EF Core

    public ShiftAssignment(
        Guid employeeId,
        Guid shiftId,
        DateTime date,
        Guid assignedBy,
        AssignmentType type = AssignmentType.Regular)
    {
        EmployeeId = employeeId;
        ShiftId = shiftId;
        Date = date;
        AssignedBy = assignedBy;
        Type = type;
        Status = AssignmentStatus.Scheduled;
    }

    public void SetRecurring(DateTime endDate, RecurrencePattern pattern)
    {
        EndDate = endDate;
        Pattern = pattern;
        Type = AssignmentType.Recurring;
    }

    public void Complete()
    {
        Status = AssignmentStatus.Completed;
    }

    public void Cancel(string? reason = null)
    {
        Status = AssignmentStatus.Cancelled;
        Notes = reason;
    }

    public void MarkAbsent()
    {
        Status = AssignmentStatus.Absent;
    }
}
