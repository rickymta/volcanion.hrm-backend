using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IInterviewRepository : IRepository<Interview>
{
    Task<IEnumerable<Interview>> GetByCandidateIdAsync(Guid candidateId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Interview>> GetByInterviewerAsync(Guid interviewerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Interview>> GetScheduledInterviewsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Interview>> GetByStatusAsync(InterviewStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Interview>> GetUpcomingInterviewsAsync(DateTime date, CancellationToken cancellationToken = default);
}
