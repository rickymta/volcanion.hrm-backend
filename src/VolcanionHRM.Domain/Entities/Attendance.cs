using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

/// <summary>
/// Attendance record for employee check-in/check-out
/// </summary>
public class Attendance : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public DateTime CheckInAt { get; private set; }
    public DateTime? CheckOutAt { get; private set; }
    public AttendanceType Type { get; private set; }
    public AttendanceSource Source { get; private set; }
    public string? Notes { get; private set; }
    public double? WorkingHours { get; private set; }
    
    // Navigation
    public Employee Employee { get; private set; } = null!;

    private Attendance() { } // For EF Core

    public Attendance(
        Guid employeeId, 
        DateTime checkInAt, 
        AttendanceType type, 
        AttendanceSource source,
        string? notes = null)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        CheckInAt = checkInAt;
        Type = type;
        Source = source;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }

    public void CheckOut(DateTime checkOutAt)
    {
        CheckOutAt = checkOutAt;
        CalculateWorkingHours();
        UpdatedAt = DateTime.UtcNow;
    }

    private void CalculateWorkingHours()
    {
        if (CheckOutAt.HasValue)
        {
            var duration = CheckOutAt.Value - CheckInAt;
            WorkingHours = duration.TotalHours;
        }
    }

    public void UpdateNotes(string notes)
    {
        Notes = notes;
        UpdatedAt = DateTime.UtcNow;
    }
}
