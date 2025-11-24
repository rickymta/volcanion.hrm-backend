using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class Candidate : BaseEntity
{
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    
    public Guid? JobPositionId { get; private set; }
    public string? AppliedPosition { get; private set; }
    public CandidateSource Source { get; private set; }
    public CandidateStatus Status { get; private set; }
    public int CurrentStage { get; private set; } = 0; // Pipeline stage
    
    public string? ResumePath { get; private set; }
    public string? CoverLetter { get; private set; }
    public decimal? ExpectedSalary { get; private set; }
    public int? YearsOfExperience { get; private set; }
    public string? Skills { get; private set; }
    public string? Education { get; private set; }
    
    public DateTime? ApplicationDate { get; private set; }
    public Guid? AssignedRecruiter { get; private set; }
    public string? Notes { get; private set; }
    
    // Ratings
    public int? OverallRating { get; private set; }
    public string? EvaluationNotes { get; private set; }
    
    // If hired
    public Guid? ConvertedToEmployeeId { get; private set; }
    public DateTime? HiredDate { get; private set; }
    
    public ICollection<Interview> Interviews { get; private set; } = new List<Interview>();

    private Candidate() { } // EF Core

    public Candidate(
        string fullName,
        string email,
        string appliedPosition,
        CandidateSource source)
    {
        FullName = fullName;
        Email = email;
        AppliedPosition = appliedPosition;
        Source = source;
        Status = CandidateStatus.New;
        ApplicationDate = DateTime.UtcNow;
    }

    public void MoveToStage(int stage)
    {
        CurrentStage = stage;
        
        Status = stage switch
        {
            1 => CandidateStatus.Screening,
            2 => CandidateStatus.Interview,
            3 => CandidateStatus.TechnicalTest,
            4 => CandidateStatus.FinalInterview,
            _ => Status
        };
    }

    public void Hire(Guid employeeId)
    {
        Status = CandidateStatus.Hired;
        ConvertedToEmployeeId = employeeId;
        HiredDate = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        Status = CandidateStatus.Rejected;
        Notes = $"Rejected: {reason}";
    }

    public void Rate(int rating, string? notes = null)
    {
        OverallRating = rating;
        EvaluationNotes = notes;
    }
}
