using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class PerformanceReview : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public Guid ReviewerId { get; private set; }
    public ReviewPeriod Period { get; private set; }
    public int Year { get; private set; }
    public int? Quarter { get; private set; }
    public int? Month { get; private set; }
    
    public DateTime ReviewDate { get; private set; }
    public ReviewStatus Status { get; private set; }
    
    // Scores (1-5 scale)
    public int? ProductivityScore { get; private set; }
    public int? QualityScore { get; private set; }
    public int? TeamworkScore { get; private set; }
    public int? LeadershipScore { get; private set; }
    public int? InitiativeScore { get; private set; }
    public decimal? OverallScore { get; private set; }
    
    public string? Strengths { get; private set; }
    public string? Weaknesses { get; private set; }
    public string? Goals { get; private set; }
    public string? Comments { get; private set; }
    
    // Employee feedback
    public string? EmployeeFeedback { get; private set; }
    public DateTime? EmployeeAcknowledgedAt { get; private set; }
    
    // KPI Achievement
    public decimal? KpiAchievementPercentage { get; private set; }
    
    public ICollection<KPI> KPIs { get; private set; } = new List<KPI>();

    private PerformanceReview() { } // EF Core

    public PerformanceReview(
        Guid employeeId,
        Guid reviewerId,
        ReviewPeriod period,
        int year)
    {
        EmployeeId = employeeId;
        ReviewerId = reviewerId;
        Period = period;
        Year = year;
        Status = ReviewStatus.Draft;
        ReviewDate = DateTime.UtcNow;
    }

    public void SetQuarter(int quarter)
    {
        if (Period != ReviewPeriod.Quarterly)
            throw new InvalidOperationException("Can only set quarter for quarterly reviews");
        Quarter = quarter;
    }

    public void SetMonth(int month)
    {
        if (Period != ReviewPeriod.Monthly)
            throw new InvalidOperationException("Can only set month for monthly reviews");
        Month = month;
    }

    public void SetScores(
        int productivity,
        int quality,
        int teamwork,
        int leadership,
        int initiative)
    {
        ProductivityScore = productivity;
        QualityScore = quality;
        TeamworkScore = teamwork;
        LeadershipScore = leadership;
        InitiativeScore = initiative;
        OverallScore = (productivity + quality + teamwork + leadership + initiative) / 5m;
    }

    public void Submit()
    {
        if (Status != ReviewStatus.Draft)
            throw new InvalidOperationException("Can only submit draft reviews");
        Status = ReviewStatus.Submitted;
    }

    public void Approve()
    {
        if (Status != ReviewStatus.Submitted)
            throw new InvalidOperationException("Can only approve submitted reviews");
        Status = ReviewStatus.Approved;
    }

    public void EmployeeAcknowledge(string? feedback = null)
    {
        EmployeeFeedback = feedback;
        EmployeeAcknowledgedAt = DateTime.UtcNow;
        Status = ReviewStatus.Acknowledged;
    }
}
