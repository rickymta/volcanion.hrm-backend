using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class Shift : BaseEntity
{
    public string Name { get; private set; }
    public string Code { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public TimeSpan? BreakDuration { get; private set; }
    public decimal WorkingHours { get; private set; }
    public ShiftType Type { get; private set; }
    public bool IsActive { get; private set; }
    public string? Description { get; private set; }
    
    // Flexible check-in/out times
    public int CheckInGracePeriodMinutes { get; private set; } = 15;
    public int CheckOutGracePeriodMinutes { get; private set; } = 15;
    
    // Shift assignments
    public ICollection<ShiftAssignment> Assignments { get; private set; } = new List<ShiftAssignment>();

    private Shift() { } // EF Core

    public Shift(
        string name,
        string code,
        TimeSpan startTime,
        TimeSpan endTime,
        ShiftType type)
    {
        Name = name;
        Code = code;
        StartTime = startTime;
        EndTime = endTime;
        Type = type;
        IsActive = true;
        WorkingHours = CalculateWorkingHours(startTime, endTime, null);
    }

    public void SetBreak(TimeSpan breakDuration)
    {
        BreakDuration = breakDuration;
        WorkingHours = CalculateWorkingHours(StartTime, EndTime, breakDuration);
    }

    public void UpdateTimes(TimeSpan startTime, TimeSpan endTime)
    {
        StartTime = startTime;
        EndTime = endTime;
        WorkingHours = CalculateWorkingHours(startTime, endTime, BreakDuration);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private decimal CalculateWorkingHours(TimeSpan start, TimeSpan end, TimeSpan? breakTime)
    {
        var totalDuration = end - start;
        if (breakTime.HasValue)
        {
            totalDuration -= breakTime.Value;
        }
        return (decimal)totalDuration.TotalHours;
    }

    public bool IsLateCheckIn(TimeSpan actualCheckIn)
    {
        var allowedCheckIn = StartTime.Add(TimeSpan.FromMinutes(CheckInGracePeriodMinutes));
        return actualCheckIn > allowedCheckIn;
    }

    public bool IsEarlyCheckOut(TimeSpan actualCheckOut)
    {
        var allowedCheckOut = EndTime.Subtract(TimeSpan.FromMinutes(CheckOutGracePeriodMinutes));
        return actualCheckOut < allowedCheckOut;
    }
}
