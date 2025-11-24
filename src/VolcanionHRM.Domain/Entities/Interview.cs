using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class Interview : BaseEntity
{
    public Guid CandidateId { get; private set; }
    public Candidate Candidate { get; private set; } = null!;
    
    public InterviewType Type { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public InterviewStatus Status { get; private set; }
    
    public string? Location { get; private set; }
    public string? MeetingLink { get; private set; }
    public Guid[] InterviewerIds { get; private set; } = Array.Empty<Guid>();
    
    public string? Notes { get; private set; }
    public string? Feedback { get; private set; }
    public int? TechnicalScore { get; private set; }
    public int? CommunicationScore { get; private set; }
    public int? CulturalFitScore { get; private set; }
    public int? OverallScore { get; private set; }
    public InterviewResult? Result { get; private set; }
    
    public DateTime? CompletedAt { get; private set; }

    private Interview() { } // EF Core

    public Interview(
        Guid candidateId,
        InterviewType type,
        DateTime scheduledDate,
        TimeSpan startTime,
        TimeSpan endTime,
        Guid[] interviewerIds)
    {
        CandidateId = candidateId;
        Type = type;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        InterviewerIds = interviewerIds;
        Status = InterviewStatus.Scheduled;
    }

    public void Reschedule(DateTime newDate, TimeSpan newStartTime, TimeSpan newEndTime)
    {
        ScheduledDate = newDate;
        StartTime = newStartTime;
        EndTime = newEndTime;
        Status = InterviewStatus.Rescheduled;
    }

    public void Complete(
        int technicalScore,
        int communicationScore,
        int culturalFitScore,
        string feedback,
        InterviewResult result)
    {
        TechnicalScore = technicalScore;
        CommunicationScore = communicationScore;
        CulturalFitScore = culturalFitScore;
        OverallScore = (technicalScore + communicationScore + culturalFitScore) / 3;
        Feedback = feedback;
        Result = result;
        Status = InterviewStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel(string reason)
    {
        Status = InterviewStatus.Cancelled;
        Notes = $"Cancelled: {reason}";
    }
}
