using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class KPI : BaseEntity
{
    public Guid? EmployeeId { get; private set; }
    public Employee? Employee { get; private set; }
    
    public Guid? DepartmentId { get; private set; }
    public Department? Department { get; private set; }
    
    public Guid? PerformanceReviewId { get; private set; }
    public PerformanceReview? PerformanceReview { get; private set; }
    
    public string Name { get; private set; }
    public string Description { get; private set; }
    public KPICategory Category { get; private set; }
    public MeasurementUnit Unit { get; private set; }
    
    public decimal TargetValue { get; private set; }
    public decimal? ActualValue { get; private set; }
    public decimal Weight { get; private set; } // Weight in overall performance (percentage)
    
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public KPIStatus Status { get; private set; }
    
    public decimal? AchievementPercentage { get; private set; }
    public string? Notes { get; private set; }
    
    public Guid CreatedBy { get; private set; }
    public DateTime? LastUpdated { get; private set; }

    private KPI() { } // EF Core

    public KPI(
        string name,
        string description,
        KPICategory category,
        MeasurementUnit unit,
        decimal targetValue,
        decimal weight,
        DateTime startDate,
        DateTime endDate,
        Guid createdBy)
    {
        Name = name;
        Description = description;
        Category = category;
        Unit = unit;
        TargetValue = targetValue;
        Weight = weight;
        StartDate = startDate;
        EndDate = endDate;
        CreatedBy = createdBy;
        Status = KPIStatus.Active;
    }

    public void AssignToEmployee(Guid employeeId)
    {
        EmployeeId = employeeId;
    }

    public void AssignToDepartment(Guid departmentId)
    {
        DepartmentId = departmentId;
    }

    public void UpdateProgress(decimal actualValue)
    {
        ActualValue = actualValue;
        AchievementPercentage = CalculateAchievement(actualValue);
        LastUpdated = DateTime.UtcNow;
        
        if (AchievementPercentage >= 100)
        {
            Status = KPIStatus.Achieved;
        }
        else if (DateTime.UtcNow > EndDate)
        {
            Status = KPIStatus.NotAchieved;
        }
        else
        {
            Status = KPIStatus.InProgress;
        }
    }

    private decimal CalculateAchievement(decimal actual)
    {
        if (TargetValue == 0) return 0;
        return Math.Round((actual / TargetValue) * 100, 2);
    }

    public void Complete()
    {
        if (!ActualValue.HasValue)
            throw new InvalidOperationException("Cannot complete KPI without actual value");
        
        Status = AchievementPercentage >= 100 ? KPIStatus.Achieved : KPIStatus.NotAchieved;
    }

    public void Cancel()
    {
        Status = KPIStatus.Cancelled;
    }
}
